// Ported from Inform 7, runtime module: Chapter 5/Backdrop Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Compiler.Runtime.RuntimeModule;
using static Quiddity.Building.Primitives;
using static Quiddity.Pipeline.KitHierarchy;

namespace Quiddity.Compiler.Runtime;

/// <summary>Compiling backdrop instances (upstream's <c>RTBackdropInstances::</c>).</summary>
public static partial class RTBackdropInstances
{
    private static BackdropsData Data(CompilerModule cm, Instance? I) =>
        (BackdropsData)Instances.AsSubject(cm, I)!.AdditionalDataForFeatures[cm.If.BackdropsFeature!.AllocationId]!;

    public static InterName? FoundInVal(CompilerModule cm, Instance? I, int many)
    {
        var d = Data(cm, I);
        d.FoundInFnIname ??= Hierarchy.MakeInameIn(cm, BackdropFoundInFnHl, RTInstances.Package(cm, I));
        d.ManyPlaces = many;
        return d.FoundInFnIname;
    }

    public static void CompileExtra(CompilerModule cm, Instance? I)
    {
        if (cm.If.KBackdrop is not null && Instances.OfKind(cm, I, cm.If.KBackdrop) != 0 &&
            Data(cm, I).FoundInFnIname is not null)
        {
            if (Data(cm, I).ManyPlaces != 0) CompileManyPlacesFn(cm, I);
            else CompileNoPlacesFn(cm, I);
        }
    }

    private static void CompileManyPlacesFn(CompilerModule cm, Instance? I)
    {
        var save = ImperativeFunctions.Begin(cm, Data(cm, I).FoundInFnIname);
        var KObject = cm.Kinds.KObject;
        foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, Instances.AsSubject(cm, I), cm.If.FoundInInf))
        {
            var loc = Backdrops.GetInferredLocation(cm, inf);
            EmitCode.Inv(cm, IfBip);
            EmitCode.Down(cm);
            if (cm.If.KRegion is not null && Instances.OfKind(cm, loc, cm.If.KRegion) != 0)
            {
                EmitCode.Call(cm, Hierarchy.Find(cm, TestregionalcontainmentHl));
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KObject, Hierarchy.Find(cm, LocationHl));
                EmitCode.ValIname(cm, KObject, RTInstances.ValueIname(cm, loc));
                EmitCode.Up(cm);
            }
            else
            {
                EmitCode.Inv(cm, EqBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KObject, Hierarchy.Find(cm, LocationHl));
                EmitCode.ValIname(cm, KObject, RTInstances.ValueIname(cm, loc));
                EmitCode.Up(cm);
            }
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Rtrue(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        EmitCode.Rfalse(cm);
        ImperativeFunctions.End(cm, save);
    }

    private static void CompileNoPlacesFn(CompilerModule cm, Instance? I)
    {
        var save = ImperativeFunctions.Begin(cm, Data(cm, I).FoundInFnIname);
        EmitCode.Rfalse(cm);
        ImperativeFunctions.End(cm, save);
    }
}
