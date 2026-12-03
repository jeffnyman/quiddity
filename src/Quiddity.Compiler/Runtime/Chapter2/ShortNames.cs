// Ported from Inform 7, runtime module: Chapter 2/Short Names.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>short_name_notice</c>.</summary>
public sealed class ShortNameNotice : Allocated
{
    public InterName? RoutineIname;
    public InterName? SnnIname;
    public Instance? Namee;
    public InferenceSubject? AfterSubject;
    public int Capped;
}

public sealed partial class RuntimeModule
{
    public Property? PCapShortName; // P_cap_short_name
}

/// <summary>
/// Short names of objects, and the functions which print the names of objects
/// named after others (upstream's <c>ShortNames::</c>).
/// </summary>
public static partial class ShortNames
{
    public static Property? CapShortNameProperty(CompilerModule cm)
    {
        if (cm.Runtime.PCapShortName is null)
        {
            var propertyIname = Hierarchy.Find(cm, RuntimeModule.CapshortnameHl);
            cm.Runtime.PCapShortName = ValueProperties.NewNamelessUsing(cm,
                cm.Kinds.KText, RTKindConstructors.KindPackage(cm, cm.Kinds.KObject), propertyIname);
            Hierarchy.MakeAvailable(cm, propertyIname);
        }
        return cm.Runtime.PCapShortName;
    }

    public static void CompileCapShortName(CompilerModule cm)
    {
        if (cm.Runtime.PCapShortName is null)
        {
            var iname = Hierarchy.Find(cm, RuntimeModule.CapshortnameHl);
            Emit.InameConstant(cm, iname, cm.Kinds.KValue, Hierarchy.Find(cm, KitHierarchy.ShortNameHl));
            Hierarchy.MakeAvailable(cm, iname);
        }
    }

    public static InterName? InameForShortNameFn(CompilerModule cm, Instance? I, InferenceSubject? subj, int capped)
    {
        var notice = cm.Foundation.Memory.Create<ShortNameNotice>();
        notice.RoutineIname = Hierarchy.MakeInameIn(cm, RuntimeModule.ShortNameFnHl, RTInstances.Package(cm, I));
        notice.Namee = I;
        notice.AfterSubject = subj;
        notice.Capped = capped;
        notice.SnnIname = Hierarchy.MakeInameIn(cm, RuntimeModule.ShortNamePropertyFnHl, RTInstances.Package(cm, I));
        var desc = Str.New();
        cm.Foundation.WriteTo(desc, "short name for ");
        Instances.Write(cm, desc, I);
        Sequence.Queue(cm, CompilationAgent, notice, desc);
        return notice.SnnIname;
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var notice = (ShortNameNotice)t!.Data!;
        var owner = Naming.ObjectThisIsNamedAfter(cm, notice.Namee);
        var save = ImperativeFunctions.Begin(cm, notice.RoutineIname);
        var NA = AssertionsAssemblies.GetNamedAfterText(cm, notice.AfterSubject);
        var KV = cm.Kinds.KValue;
        if (notice.Capped != 0)
        {
            var porname = Hierarchy.Find(cm, KitHierarchy.PrintorrunHl);
            EmitCode.Inv(cm, Primitives.IfelseBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.PropertyarrayBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KV, RTKindIDs.WeakIname(cm, cm.Kinds.KObject));
            EmitCode.ValIname(cm, KV, RTInstances.ValueIname(cm, owner));
            EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, RuntimeModule.CapshortnameHl));
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Call(cm, porname);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KV, RTInstances.ValueIname(cm, owner));
            EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, RuntimeModule.CapshortnameHl));
            EmitCode.ValNumber(cm, 1);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Call(cm, porname);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KV, RTInstances.ValueIname(cm, owner));
            EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KitHierarchy.ShortNameHl));
            EmitCode.ValNumber(cm, 1);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        else
        {
            var psnname = Hierarchy.Find(cm, KitHierarchy.PrintshortnameHl);
            EmitCode.Call(cm, psnname);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KV, RTInstances.ValueIname(cm, owner));
            EmitCode.Up(cm);
        }
        EmitCode.Inv(cm, Primitives.PrintBip);
        EmitCode.Down(cm);
        EmitCode.ValText(cm, Str.Literal("'s "));
        EmitCode.Up(cm);

        var SNAMES = Str.New();
        for (var j = Wordings.FirstWn(NA); j >= 0 && j <= Wordings.LastWn(NA); j++)
        {
            TranscodeText.FromWideString(cm, SNAMES, cm.Words.Lexer.WordRawText(j), 0);
            if (j < Wordings.LastWn(NA)) cm.Foundation.WriteTo(SNAMES, " ");
        }
        EmitCode.Inv(cm, Primitives.PrintBip);
        EmitCode.Down(cm);
        EmitCode.ValText(cm, SNAMES);
        EmitCode.Up(cm);

        EmitCode.Rtrue(cm);
        ImperativeFunctions.End(cm, save);
        TextLiterals.CompileSBArray(cm, notice.SnnIname, notice.RoutineIname, 0);
    }
}
