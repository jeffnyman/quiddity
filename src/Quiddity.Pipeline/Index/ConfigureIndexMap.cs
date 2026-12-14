// Ported from Inform 7, inter/index-module: Chapter 4/Map Configuration.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Index;

/// <summary>
/// One mapping parameter at one scope (upstream's <c>plotting_parameter</c>): its value,
/// textual or numeric according to its type, and whether it is specified there.
/// </summary>
public struct PlottingParameter
{
    public bool Specified;
    /// <summary>Its name (used only in global scope).</summary>
    public TextStream? Name;
    public string? NameInit;
    /// <summary>One of the <c>*Mdt</c> types (used only in global scope).</summary>
    public int ParameterDataType;
    public TextStream? TextualValue;
    public string? TextualValueInit;
    public int NumericValue;

    public PlottingParameter(bool specified, string nameInit, int type, string? textualValueInit, int numericValue)
    {
        Specified = specified;
        NameInit = nameInit;
        ParameterDataType = type;
        TextualValueInit = textualValueInit;
        NumericValue = numericValue;
    }
}

/// <summary>
/// The mapping parameters of one map object, inheriting those of a wider scope
/// (upstream's <c>map_parameter_scope</c>). Upstream copies these by value in places;
/// <see cref="CopyOf"/> does the same.
/// </summary>
public sealed class MapParameterScope
{
    public MapParameterScope? WiderScope;
    public PlottingParameter[] Values = new PlottingParameter[ConfigureIndexMap.NoMapParameters];

    public MapParameterScope CopyOf() => new() { WiderScope = WiderScope, Values = (PlottingParameter[])Values.Clone() };
}

/// <summary>A freestanding piece of text written on the map (upstream's <c>rubric_holder</c>).</summary>
public sealed class RubricHolder
{
    public TextStream? Annotation;
    public int PointSize;
    public TextStream? Font;
    public TextStream? Colour;
    public int AtOffset;
    public FauxInstance? OffsetFrom;
}

/// <summary>
/// One horizontal level of the EPS map (upstream's <c>EPS_map_level</c>). Upstream
/// loops over every level ever created, and tests whether a level was the first, so
/// these are registered in creation order.
/// </summary>
public sealed class EpsMapLevel : Allocated
{
    public int Width;
    public int ActualHeight;
    public int Height;
    /// <summary>
    /// The title of the level. Upstream gives only the top super-level a stream for this,
    /// so for the room levels it is the null stream, and their titles are empty.
    /// </summary>
    public TextStream? Titling;
    public int TitlingPointSize;
    public int MapLevel;
    public int YMax;
    public int YMin;
    public bool ContainsRooms;
    public bool ContainsTitling;
    public int EpsOrigin;
    public MapParameterScope MapParameters = new();
}

/// <summary>
/// Configuration parameters for the EPS and HTML maps (upstream's
/// <c>ConfigureIndexMap::</c>): in effect the variables of a small language, held at
/// many scopes, each inheriting from a wider one.
/// </summary>
public static class ConfigureIndexMap
{
    public const int IntMdt = 1;
    public const int BoolMdt = 2;
    public const int TextMdt = 3;
    public const int ColMdt = 4;
    public const int FontMdt = 5;
    public const int OffMdt = 6;

    public const int NoMapParameters = 34;

    /// <summary>Upstream's <c>initial_global_map_scope</c>, before its names and texts are made.</summary>
    private static readonly PlottingParameter[] InitialGlobalMapScope =
    [
        new(true, "font", FontMdt, "Helvetica", 0),
        new(true, "minimum-map-width", IntMdt, null, 72 * 5),
        new(true, "title", TextMdt, "Map", 0),
        new(true, "title-size", IntMdt, null, 24),
        new(true, "title-font", FontMdt, "<font>", 0),
        new(true, "title-colour", ColMdt, "000000", 0),
        new(true, "map-outline", BoolMdt, null, 1),
        new(true, "border-size", IntMdt, null, 12),
        new(true, "vertical-spacing", IntMdt, null, 6),
        new(true, "monochrome", BoolMdt, null, 0),
        new(true, "annotation-size", IntMdt, null, 8),
        new(true, "annotation-length", IntMdt, null, 8),
        new(true, "annotation-font", FontMdt, "<font>", 0),
        new(true, "subtitle", TextMdt, "Map", 0),
        new(true, "subtitle-size", IntMdt, null, 16),
        new(true, "subtitle-font", FontMdt, "<font>", 0),
        new(true, "subtitle-colour", ColMdt, "000000", 0),
        new(true, "grid-size", IntMdt, null, 72),
        new(true, "route-stiffness", IntMdt, null, 100),
        new(true, "route-thickness", IntMdt, null, 1),
        new(true, "route-colour", ColMdt, "000000", 0),
        new(true, "room-offset", OffMdt, null, 0),
        new(true, "room-size", IntMdt, null, 36),
        new(true, "room-colour", ColMdt, "DDDDDD", 0),
        new(true, "room-name", TextMdt, "", 0),
        new(true, "room-name-size", IntMdt, null, 12),
        new(true, "room-name-font", FontMdt, "<font>", 0),
        new(true, "room-name-colour", ColMdt, "000000", 0),
        new(true, "room-name-length", IntMdt, null, 5),
        new(true, "room-name-offset", OffMdt, null, 0),
        new(true, "room-outline", BoolMdt, null, 1),
        new(true, "room-outline-colour", ColMdt, "000000", 0),
        new(true, "room-outline-thickness", IntMdt, null, 1),
        new(true, "room-shape", TextMdt, "square", 0),
    ];

    public static int TypeOfParameter(int indexOfParameter) =>
        InitialGlobalMapScope[indexOfParameter].ParameterDataType;

    /// <summary>A fresh global scope, with every parameter at its default value.</summary>
    public static MapParameterScope GlobalSettings()
    {
        var scope = new MapParameterScope();
        for (var p = 0; p < NoMapParameters; p++)
        {
            var v = InitialGlobalMapScope[p];
            v.Name = Str.New();
            Streams.WriteWideString(v.Name, v.NameInit!);
            v.TextualValue = Str.New();
            if (v.TextualValueInit is not null) Streams.WriteWideString(v.TextualValue, v.TextualValueInit);
            scope.Values[p] = v;
        }
        return scope;
    }

    /// <summary>Initialises a non-global scope, in which nothing is specified.</summary>
    public static void PrepareMapParameterScope(MapParameterScope scope, IndexSession session)
    {
        scope.WiderScope = Indexing.GetGlobalMapScope(session);
        for (var s = 0; s < NoMapParameters; s++)
        {
            scope.Values[s].Specified = false;
            scope.Values[s].Name = null;
            scope.Values[s].TextualValue = null;
            scope.Values[s].NumericValue = 0;
        }
    }

    public static int GetMapVariableIndex(TextStream? name, IndexSession session)
    {
        var s = GetMapVariableIndexForgivingly(name, session);
        if (s < 0)
        {
            session.F.Log("Tried to look up <%S>\n", name);
            InternalErrorException.Raise("looked up non-existent map variable", "inter/index-module/Chapter 4/Map Configuration.w", 128);
        }
        return s;
    }

    public static int GetMapVariableIndexFromWchar(string wcName)
    {
        for (var s = 0; s < NoMapParameters; s++)
            if (InitialGlobalMapScope[s].NameInit is { } n && string.CompareOrdinal(wcName, n) == 0)
                return s;
        return -1;
    }

    public static int GetMapVariableIndexForgivingly(TextStream? name, IndexSession session)
    {
        var global = Indexing.GetGlobalMapScope(session);
        for (var s = 0; s < NoMapParameters; s++)
            if (global.Values[s].Name is not null && Str.Cmp(name, global.Values[s].Name) == 0)
                return s;
        return -1;
    }

    /// <summary>
    /// Sets a parameter (to the text, or to the number if <paramref name="isInt"/>) in a
    /// scope: the one given, or else that of a room or region, or else the global one.
    /// </summary>
    public static void PutMp(TextStream? name, MapParameterScope? scope, FauxInstance? scopeI,
        TextStream? putString, int putInteger, bool isInt, IndexSession session)
    {
        if (scope is null)
        {
            if (scopeI is null) scope = Indexing.GetGlobalMapScope(session);
            else scope = FauxInstances.GetParameters(scopeI);
        }
        if (Str.Cmp(name, Str.Literal("room-colour")) == 0)
        {
            if (scope == Indexing.GetGlobalMapScope(session))
                session.ChangedGlobalRoomColour = true;
            if (scopeI is not null) scopeI.Fimd.Colour = putString;
        }
        if (Str.Cmp(name, Str.Literal("room-name-colour")) == 0)
            if (scopeI is not null) scopeI.Fimd.TextColour = putString;
        if (isInt) PutIntMp(name, scope, putInteger, session);
        else PutTextMp(name, scope, putString, session);
    }

    public static TextStream? GetTextMp(TextStream? name, MapParameterScope? scope, IndexSession session)
    {
        var s = GetMapVariableIndex(name, session);
        scope ??= Indexing.GetGlobalMapScope(session);
        while (scope!.Values[s].Specified == false)
        {
            scope = scope.WiderScope;
            if (scope is null) InternalErrorException.Raise("scope exhausted in looking up map parameter", "inter/index-module/Chapter 4/Map Configuration.w", 184);
        }
        if (Str.Ne(name, Str.Literal("font")) && Str.Eq(scope!.Values[s].TextualValue, Str.Literal("<font>")))
            return GetTextMp(Str.Literal("font"), null, session);
        return scope!.Values[s].TextualValue;
    }

    public static void PutTextMp(TextStream? name, MapParameterScope? scope, TextStream? val, IndexSession session)
    {
        var s = GetMapVariableIndex(name, session);
        scope ??= Indexing.GetGlobalMapScope(session);
        scope.Values[s].Specified = true;
        scope.Values[s].TextualValue = Str.Duplicate(val);
    }

    public static int GetIntMp(TextStream? name, MapParameterScope? scope, IndexSession session)
    {
        var s = GetMapVariableIndex(name, session);
        scope ??= Indexing.GetGlobalMapScope(session);
        while (scope!.Values[s].Specified == false)
        {
            scope = scope.WiderScope;
            if (scope is null) InternalErrorException.Raise("scope exhausted in looking up map parameter", "inter/index-module/Chapter 4/Map Configuration.w", 208);
        }
        return scope!.Values[s].NumericValue;
    }

    public static void PutIntMp(TextStream? name, MapParameterScope? scope, int val, IndexSession session)
    {
        var s = GetMapVariableIndex(name, session);
        scope ??= Indexing.GetGlobalMapScope(session);
        scope.Values[s].Specified = true;
        scope.Values[s].NumericValue = val;
    }

    /// <summary>The directions at which arrows for UP, DOWN, IN and OUT are drawn on EPS maps.</summary>
    public static readonly Vector UVectorEps = new(2, 3, 0);
    public static readonly Vector DVectorEps = new(-2, -3, 0);
    public static readonly Vector InVectorEps = new(3, 2, 0);
    public static readonly Vector OutVectorEps = new(-3, -2, 0);
}
