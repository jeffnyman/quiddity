// Ported from Inform 7, inter/index-module: Chapter 2/Faux Scenes.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>A scene as the index sees it (upstream's <c>simplified_scene</c>), whose allocation ID reaches the HTML.</summary>
public sealed class SimplifiedScene : Allocated
{
    public InterPackage Pack = null!;
    public int NoEnds;
    public SimplifiedEnd?[] Ends = new SimplifiedEnd?[FauxScenes.MaxSceneEnds];
    public bool IndexedAlready;
}

/// <summary>A way for a scene to end, or begin (upstream's <c>simplified_end</c>).</summary>
public sealed class SimplifiedEnd
{
    public InterPackage EndPack = null!;
    /// <summary>The first of a linked list.</summary>
    public SimplifiedConnector? AnchorConnectors;
}

/// <summary>A connection from a scene end to another scene (upstream's <c>simplified_connector</c>).</summary>
public sealed class SimplifiedConnector
{
    public InterPackage ConPack = null!;
    public SimplifiedScene? ConnectTo;
    /// <summary>The next in the list of connectors for a scene end.</summary>
    public SimplifiedConnector? Next;
}

/// <summary>
/// A simple graph of scenes, ends and connectors, made from the <c>_scene</c>,
/// <c>_scene_end</c> and <c>_scene_connector</c> packages (upstream's <c>FauxScenes::</c>).
/// </summary>
public static class FauxScenes
{
    /// <summary>This must exceed 31.</summary>
    public const int MaxSceneEnds = 32;

    public static void ListOfFauxScenes(IndexSession session)
    {
        var L = new List<SimplifiedScene>();
        session.ListOfScenes = L;
        var I = Indexing.GetTree(session);
        var inv = Indexing.GetInventory(session);
        InterNodeList.ArraySort(inv.SceneNodes, SceneOrder);
        InterNodeList.ArraySort(inv.RulebookNodes, MakeSynopticModuleStage.ModuleOrder);
        foreach (var (scenePack, _) in IndexUtilities.InventoryPackages(inv.SceneNodes))
            L.Add(Simplified(I, scenePack, session));
    }

    /// <summary>The Entire Game first, and then the rest in alphabetical order.</summary>
    public static int SceneOrder(InaEntry E1, InaEntry E2)
    {
        var sc1 = PackageInstruction.AtThisHead(E1.Node);
        var sc2 = PackageInstruction.AtThisHead(E2.Node);
        if (Metadata.ReadOptionalNumeric(sc1, Str.Literal("^is_entire_game")) != 0) return -1;
        if (Metadata.ReadOptionalNumeric(sc2, Str.Literal("^is_entire_game")) != 0) return 1;
        var SW1 = Metadata.RequiredTextual(sc1, Str.Literal("^name"));
        var SW2 = Metadata.RequiredTextual(sc2, Str.Literal("^name"));
        return Str.Cmp(SW1, SW2);
    }

    public static SimplifiedScene Simplified(InterTree I, InterPackage scPack, IndexSession session)
    {
        var ssc = session.F.Memory.Create<SimplifiedScene>();
        ssc.Pack = scPack;
        ssc.NoEnds = 0;
        ssc.IndexedAlready = false;
        foreach (var endPack in InterTree.Subpackages(scPack, Str.Literal("_scene_end")))
        {
            var se = new SimplifiedEnd { EndPack = endPack, AnchorConnectors = null };
            foreach (var conPack in InterTree.Subpackages(endPack, Str.Literal("_scene_connector")))
            {
                var scon = new SimplifiedConnector { ConPack = conPack, Next = null };
                if (se.AnchorConnectors is null)
                {
                    se.AnchorConnectors = scon;
                }
                else
                {
                    var last = se.AnchorConnectors;
                    while (last is not null && last.Next is not null) last = last.Next;
                    last!.Next = scon;
                }
                scon.ConnectTo = null;
            }
            if (ssc.NoEnds >= MaxSceneEnds) InternalErrorException.Raise("too many scene ends", "inter/index-module/Chapter 2/Faux Scenes.w", 96);
            ssc.Ends[ssc.NoEnds++] = se;
        }
        return ssc;
    }

    public static bool IsEntireGame(SimplifiedScene ssc) =>
        Metadata.ReadOptionalNumeric(ssc.Pack, Str.Literal("^is_entire_game")) != 0;

    public static bool Recurs(SimplifiedScene ssc) =>
        Metadata.ReadOptionalNumeric(ssc.Pack, Str.Literal("^recurs")) != 0;

    public static bool NeverEnds(SimplifiedScene ssc) =>
        Metadata.ReadOptionalNumeric(ssc.Pack, Str.Literal("^never_ends")) != 0;

    public static bool StartsAtStartOfPlay(SimplifiedScene ssc) =>
        Metadata.ReadOptionalNumeric(ssc.Pack, Str.Literal("^starts")) != 0;

    public static bool StartsOnCondition(SimplifiedScene ssc) =>
        Metadata.ReadOptionalNumeric(ssc.Pack, Str.Literal("^starts_on_condition")) != 0;

    public static int NoEnds(SimplifiedScene ssc) => ssc.NoEnds;

    public static TextStream? SceneName(SimplifiedScene ssc) =>
        Metadata.RequiredTextual(ssc.Pack, Str.Literal("^name"));

    public static TextStream? EndName(SimplifiedEnd se) =>
        Metadata.RequiredTextual(se.EndPack, Str.Literal("^name"));

    public static TextStream? AnchorCondition(SimplifiedEnd se) =>
        Metadata.RequiredTextual(se.EndPack, Str.Literal("^condition"));

    public static bool HasAnchorCondition(SimplifiedEnd se) => Str.Len(AnchorCondition(se)) > 0;

    public static int AnchorConditionSetAt(SimplifiedEnd se) =>
        unchecked((int)Metadata.ReadOptionalNumeric(se.EndPack, Str.Literal("^at")));

    public static InterSymbol? EndRulebook(SimplifiedEnd se) =>
        Metadata.OptionalSymbol(se.EndPack, Str.Literal("^rulebook"));

    /// <summary>The scene a connector leads to, found once and then cached.</summary>
    public static SimplifiedScene ConnectsTo(SimplifiedConnector scon, IndexSession session)
    {
        if (scon.ConnectTo is not null) return scon.ConnectTo;
        var scSymbol = Metadata.OptionalSymbol(scon.ConPack, Str.Literal("^to"));
        if (scSymbol is not null)
        {
            var toPack = InterPackage.Container(scSymbol.DefinitionNode);
            foreach (var ssc in Indexing.GetListOfScenes(session))
                if (ssc.Pack == toPack)
                {
                    scon.ConnectTo = ssc;
                    return ssc;
                }
        }
        return InternalErrorException.Raise<SimplifiedScene>("scene metadata broken: bad connector", "inter/index-module/Chapter 2/Faux Scenes.w", 175);
    }

    public static int SconEnd(SimplifiedConnector scon) =>
        unchecked((int)Metadata.ReadNumeric(scon.ConPack, Str.Literal("^end")));

    public static int SconAt(SimplifiedConnector scon) =>
        unchecked((int)Metadata.ReadNumeric(scon.ConPack, Str.Literal("^at")));
}
