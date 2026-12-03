// Ported from Inform 7, runtime module: Chapter 5/Door Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>door_dir_notice</c>.</summary>
public sealed class DoorDirNotice : Allocated
{
    public InterName? DdnIname;
    public Instance? Door;
    public Instance? R1;
    public Instance? D1;
    public Instance? D2;
}

/// <summary>Upstream's <c>door_to_notice</c>.</summary>
public sealed class DoorToNotice : Allocated
{
    public InterName? DtnIname;
    public Instance? Door;
    public Instance? R1;
    public Instance? R2;
}

public static partial class RTDoors
{
    public static ParseNode? DoorDirFor2Sided(CompilerModule cm, Instance? I, Instance? R1, Instance? D1, Instance? D2) =>
        throw Seam.NotPorted("RTDoors__door_dir_for_2_sided");

    public static void DoorDirAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTDoors__door_dir_agent");

    public static ParseNode? DoorToFor2Sided(CompilerModule cm, Instance? I, Instance? R1, Instance? R2) =>
        throw Seam.NotPorted("RTDoors__door_to_for_2_sided");

    public static void DoorToAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTDoors__door_to_agent");

    public static ParseNode? FoundInFor2Sided(CompilerModule cm, Instance? I, Instance? R1, Instance? R2) =>
        throw Seam.NotPorted("RTDoors__found_in_for_2_sided");
}
