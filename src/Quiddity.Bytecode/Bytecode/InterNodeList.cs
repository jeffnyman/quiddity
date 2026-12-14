// Ported from Inform 7, inter/bytecode-module: Chapter 2/Inter Node Lists.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>
/// A list of nodes held as a warehouse resource (upstream's <c>inter_node_list</c>),
/// together with upstream's <c>InterNodeList::</c> functions.
/// </summary>
public sealed class InterNodeList
{
    /// <summary>The nodes, in the order added, or null if none has been (upstream's <c>the_nodes</c>).</summary>
    public List<InterTreeNode>? TheNodes { get; internal set; }

    public static InterNodeList New() => new();

    public static void Add(InterNodeList? FL, InterTreeNode? F)
    {
        if (F is null) InternalErrorException.Raise("linked invalid node", "inter/bytecode-module/Chapter 2/Inter Node Lists.w", 22);
        if (FL is null) InternalErrorException.Raise("bad node list", "inter/bytecode-module/Chapter 2/Inter Node Lists.w", 23);
        FL!.TheNodes ??= [];
        FL.TheNodes.Add(F!);
    }

    public static bool Empty(InterNodeList? FL) => FL is null || FL.TheNodes is null || FL.TheNodes.Count == 0;

    /// <summary>Upstream's <c>LOOP_THROUGH_INTER_NODE_LIST(F, ifl)</c>.</summary>
    public static IEnumerable<InterTreeNode> Nodes(InterNodeList? ifl) => ifl?.TheNodes ?? [];

    public static InterNodeArray NewArray() => new();

    public static int ArrayLen(InterNodeArray? NL)
    {
        if (NL is null) InternalErrorException.Raise("null inter_node_array", "inter/bytecode-module/Chapter 2/Inter Node Lists.w", 68);
        return NL!.List.Count;
    }

    public static void ArrayAdd(InterNodeArray? NL, InterTreeNode? P)
    {
        if (NL is null) InternalErrorException.Raise("null inter_node_array", "inter/bytecode-module/Chapter 2/Inter Node Lists.w", 77);
        NL!.List.Add(new InaEntry(NL.List.Count, P!));
    }

    /// <summary>
    /// Sorts the array as upstream does, with C's <c>qsort</c> (see <see cref="QSort"/>):
    /// several comparisons upstream sorts with can return 0 for distinct entries.
    /// </summary>
    public static void ArraySort(InterNodeArray? NL, Comparison<InaEntry> cmp)
    {
        if (NL is null) InternalErrorException.Raise("null inter_node_array", "inter/bytecode-module/Chapter 2/Inter Node Lists.w", 106);
        if (NL!.List.Count > 0)
        {
            var a = NL.List.ToArray();
            QSort.Sort(a, cmp);
            NL.List.Clear();
            NL.List.AddRange(a);
        }
    }
}

/// <summary>An entry in an <see cref="InterNodeArray"/> (upstream's <c>ina_entry</c>).</summary>
public readonly record struct InaEntry(int SortKey, InterTreeNode Node);

/// <summary>A sortable array of nodes (upstream's <c>inter_node_array</c>).</summary>
public sealed class InterNodeArray
{
    public List<InaEntry> List { get; } = [];
}
