// Ported from Inform 7, runtime module: Chapter 5/Region Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

using static RuntimeModule;
using static Quiddity.Pipeline.KitHierarchy;

/// <summary>To compile the found-in functions of regions (upstream's <c>RTRegionInstances::</c>).</summary>
public static partial class RTRegionInstances
{
    private static RegionsData Data(CompilerModule cm, Instance? I) =>
        (RegionsData)Instances.AsSubject(cm, I)!.AdditionalDataForFeatures[cm.If.RegionsFeature!.AllocationId]!;

    public static InterName? FoundInIname(CompilerModule cm, Instance? I)
    {
        var rd = Data(cm, I);
        rd.InRegionIname ??= Hierarchy.MakeInameIn(cm, RegionFoundInFnHl, RTInstances.Package(cm, I));
        return rd.InRegionIname;
    }

    public static void CompileExtra(CompilerModule cm, Instance? I)
    {
        if ((cm.If.KRegion is not null) && (Instances.OfKind(cm, I, cm.If.KRegion) != 0))
        {
            var iname = FoundInIname(cm, I);
            var save = ImperativeFunctions.Begin(cm, iname);
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Call(cm, Hierarchy.Find(cm, TestregionalcontainmentHl));
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, cm.Kinds.KObject, Hierarchy.Find(cm, LocationHl));
            EmitCode.ValIname(cm, cm.Kinds.KObject, RTInstances.ValueIname(cm, I));
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Rtrue(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Rfalse(cm);
            ImperativeFunctions.End(cm, save);
        }
    }
}
