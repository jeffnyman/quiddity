// Ported from Inform 7, knowledge module: Chapter 2/Ordering Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public Instance? FirstInstanceInList; // first_instance_in_list
    public Instance?[]? NextInstanceInCurrentList; // next_instance_in_current_list
    public Instance? LastInstanceInList; // last_instance_in_list
}

public static partial class OrderingInstances
{
    /// <summary>Upstream's <c>FIRST_IN_INSTANCE_ORDERING</c>.</summary>
    public static Instance? FirstInInstanceOrdering(CompilerModule cm) => cm.Knowledge.FirstInstanceInList;

    /// <summary>Upstream's <c>NEXT_IN_INSTANCE_ORDERING(I)</c>.</summary>
    public static Instance? NextInInstanceOrdering(CompilerModule cm, Instance I) =>
        cm.Knowledge.NextInstanceInCurrentList![I.AllocationId];

    /// <summary>Upstream's <c>LOOP_THROUGH_INSTANCE_ORDERING(I)</c>.</summary>
    public static IEnumerable<Instance> LoopThroughInstanceOrdering(CompilerModule cm)
    {
        for (var I = FirstInInstanceOrdering(cm); I is not null; I = NextInInstanceOrdering(cm, I))
            yield return I;
    }

    public static void Begin(CompilerModule cm)
    {
        var k = cm.Knowledge;
        var nc = cm.Foundation.Memory.NumberCreated<Instance>();
        k.NextInstanceInCurrentList ??= new Instance?[nc];
        for (var i = 0; i < nc; i++) k.NextInstanceInCurrentList[i] = null;
        k.FirstInstanceInList = null;
        k.LastInstanceInList = null;
    }

    public static void PlaceNext(CompilerModule cm, Instance? I)
    {
        var k = cm.Knowledge;
        if (k.LastInstanceInList is null)
            k.FirstInstanceInList = I;
        else
            k.NextInstanceInCurrentList![k.LastInstanceInList.AllocationId] = I;
        k.LastInstanceInList = I;
    }

    public static void ObjectsInDefinitionSequence(CompilerModule cm)
    {
        Begin(cm);
        foreach (var I in Instances.LoopOverInstances(cm, cm.Kinds.KObject))
            PlaceNext(cm, I);
    }
}
