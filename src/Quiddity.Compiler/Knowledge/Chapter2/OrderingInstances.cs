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
    public static void Begin(CompilerModule cm) =>
        throw Seam.NotPorted("OrderingInstances__begin");

    public static void PlaceNext(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("OrderingInstances__place_next");

    public static void ObjectsInDefinitionSequence(CompilerModule cm) =>
        throw Seam.NotPorted("OrderingInstances__objects_in_definition_sequence");
}
