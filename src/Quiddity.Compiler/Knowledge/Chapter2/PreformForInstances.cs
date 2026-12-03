// Ported from Inform 7, knowledge module: Chapter 2/Preform for Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeNonterminals
{
    private int SObjectInstanceR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_object_instance_NTMR");

    private int SNonObjectInstanceR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_non_object_instance_NTMR");

    private int SInstanceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_instance_NTMC");

    private int InstanceOfObjectR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("instance_of_object_NTMR");

    private int InstanceOfNonObjectR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("instance_of_non_object_NTMR");

    private int InstanceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("instance_NTMC");
}

public static partial class InstancesPreform
{
    public static void CreateAsNoun(CompilerModule cm, Instance? I, Kind? K, Wording W) =>
        throw Seam.NotPorted("InstancesPreform__create_as_noun");
}
