// Ported from Inform 7, runtime module: Chapter 5/Door Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Compiler.Runtime.RuntimeModule;
using static Quiddity.Building.Primitives;
using static Quiddity.Pipeline.KitHierarchy;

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

/// <summary>Compiling the functions for two-sided doors (upstream's <c>RTDoors::</c>).</summary>
public static partial class RTDoors
{
    public static ParseNode? DoorDirFor2Sided(CompilerModule cm, Instance? I, Instance? R1, Instance? D1, Instance? D2)
    {
        var notice = cm.Foundation.Memory.Create<DoorDirNotice>();
        notice.DdnIname = Hierarchy.MakeInameIn(cm, TsdDoorDirFnHl, RTInstances.Package(cm, I));
        notice.Door = I;
        notice.R1 = R1;
        notice.D1 = D1;
        notice.D2 = D2;
        var desc = Str.New();
        cm.Foundation.WriteTo(desc, "door_dir for ");
        Instances.Write(cm, desc, I);
        Sequence.Queue(cm, DoorDirAgent, notice, desc);
        return Rvalues.FromIname(cm, notice.DdnIname);
    }

    public static void DoorDirAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var notice = (DoorDirNotice)t!.Data!;
        var save = ImperativeFunctions.Begin(cm, notice.DdnIname);
        var loc_s = BeginLocationCheck(cm);

        EmitCode.Inv(cm, IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, cm.Kinds.KValue, loc_s);
        EmitCode.ValIname(cm, cm.Kinds.KValue, RTInstances.ValueIname(cm, notice.R1));
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue,
            RTInstances.ValueIname(cm, Map.GetValueOfOppositeProperty(cm, notice.D1)));
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue,
            RTInstances.ValueIname(cm, Map.GetValueOfOppositeProperty(cm, notice.D2)));
        EmitCode.Up(cm);

        ImperativeFunctions.End(cm, save);
    }

    public static ParseNode? DoorToFor2Sided(CompilerModule cm, Instance? I, Instance? R1, Instance? R2)
    {
        var notice = cm.Foundation.Memory.Create<DoorToNotice>();
        notice.DtnIname = Hierarchy.MakeInameIn(cm, TsdDoorToFnHl, RTInstances.Package(cm, I));
        notice.Door = I;
        notice.R1 = R1;
        notice.R2 = R2;
        var desc = Str.New();
        cm.Foundation.WriteTo(desc, "door_to for ");
        Instances.Write(cm, desc, I);
        Sequence.Queue(cm, DoorToAgent, notice, desc);
        return Rvalues.FromIname(cm, notice.DtnIname);
    }

    public static void DoorToAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var notice = (DoorToNotice)t!.Data!;
        var save = ImperativeFunctions.Begin(cm, notice.DtnIname);
        var loc_s = BeginLocationCheck(cm);

        EmitCode.Inv(cm, IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, cm.Kinds.KValue, loc_s);
        EmitCode.ValIname(cm, cm.Kinds.KValue, RTInstances.ValueIname(cm, notice.R1));
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue, RTInstances.ValueIname(cm, notice.R2));
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue, RTInstances.ValueIname(cm, notice.R1));
        EmitCode.Up(cm);

        ImperativeFunctions.End(cm, save);
    }

    /// <summary>
    /// The opening common to both agents: a local <c>loc</c> set to the location,
    /// or to the real location if that is the dark.
    /// </summary>
    private static InterSymbol? BeginLocationCheck(CompilerModule cm)
    {
        var KValue = cm.Kinds.KValue;
        var loc = LocalVariables.NewInternalCommented(cm, Str.Literal("loc"), Str.Literal("room of actor"));
        var loc_s = LocalVariables.Declare(cm, loc);
        EmitCode.Inv(cm, StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KValue, loc_s);
        EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, LocationHl));
        EmitCode.Up(cm);

        EmitCode.Inv(cm, IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, loc_s);
        EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, ThedarkHl));
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KValue, loc_s);
        EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, RealLocationHl));
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        return loc_s;
    }

    public static ParseNode? FoundInFor2Sided(CompilerModule cm, Instance? I, Instance? R1, Instance? R2)
    {
        var PR = Hierarchy.PackageWithin(cm, InlinePropertiesHap, RTInstances.Package(cm, I));
        var S = Hierarchy.MakeInameIn(cm, InlinePropertyHl, PR);
        var save = EmitArrays.BeginInline(cm, S, cm.Kinds.KValue);
        EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, R1));
        EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, R2));
        EmitArrays.End(cm, save);
        return Rvalues.FromIname(cm, S);
    }
}
