// Ported from Inform 7, runtime module: Chapter 2/Showme Command.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public sealed partial class RuntimeModule
{
    public int ShowmeIsActive; // SHOWME_is_active
}

/// <summary>
/// The SHOWME testing command: functions printing the properties of kinds and
/// instances (upstream's <c>RTShowmeCommand::</c>).
/// </summary>
public static partial class RTShowmeCommand
{
    public static void Start(CompilerModule cm) => cm.Runtime.ShowmeIsActive = 1;

    public static int NeededForKind(CompilerModule cm, Kind? K)
    {
        if (cm.Runtime.ShowmeIsActive == 0) return 0;
        var subj = KindSubjects.FromKind(cm, K);
        foreach (var prn in cm.Foundation.Memory.LoopOver<Property>())
            if (IsPropertyWorthSHOWME(cm, subj, prn, null, null) != 0)
                return 1;
        return 0;
    }

    public static int NeededForInstance(CompilerModule cm, Instance? I)
    {
        if (cm.Runtime.ShowmeIsActive == 0) return 0;
        var subj = Instances.AsSubject(cm, I);
        foreach (var prn in cm.Foundation.Memory.LoopOver<Property>())
            if (IsPropertyWorthSHOWME(cm, subj, prn, null, null) != 0)
                return 1;
        return 0;
    }

    public static void CompileKindShowmeFn(CompilerModule cm, InterName? iname, Kind? K) =>
        CompileShowmeFn(cm, iname, KindSubjects.FromKind(cm, K));

    public static void CompileInstanceShowmeFn(CompilerModule cm, InterName? iname, Instance? I) =>
        CompileShowmeFn(cm, iname, Instances.AsSubject(cm, I));

    private static void CompileShowmeFn(CompilerModule cm, InterName? iname, InferenceSubject? subj)
    {
        var save = ImperativeFunctions.Begin(cm, iname);
        var whichS = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("which"));
        var naS = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("na"));
        var t0S = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("t_0"));
        var KV = cm.Kinds.KValue;
        EmitCode.Inv(cm, Primitives.IfdebugBip);
        EmitCode.Down(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.IfelseBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV, whichS);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        CompileSHOWMETypeSubj(cm, 1, subj, t0S, naS);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        CompileSHOWMETypeSubj(cm, 0, subj, t0S, naS);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV, naS);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        ImperativeFunctions.End(cm, save);
    }

    public static void CompileSHOWMETypeSubj(CompilerModule cm, int val, InferenceSubject? subj, InterSymbol? t0S, InterSymbol? naS)
    {
        var todo = false;
        foreach (var prn in cm.Foundation.Memory.LoopOver<Property>())
            if (Properties.IsValueProperty(cm, prn) == val)
                if (IsPropertyWorthSHOWME(cm, subj, prn, t0S, naS) != 0)
                    todo = true;
        if (!todo) return;
        var KV = cm.Kinds.KValue;

        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        InferenceSubjects.EmitElementOfCondition(cm, subj, t0S);
        EmitCode.Code(cm);
        EmitCode.Down(cm);

        var divider = Str.Literal("; ");
        if (val != 0) divider = Str.Literal("\n");
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.GtBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV, naS);
        EmitCode.ValNumber(cm, 0);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KV, naS);
        EmitCode.ValNumber(cm, 0);
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.PrintBip);
        EmitCode.Down(cm);
        EmitCode.ValText(cm, divider);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        foreach (var prn in cm.Foundation.Memory.LoopOver<Property>())
            if (Properties.IsValueProperty(cm, prn) == val)
                CompilePropertySHOWME(cm, subj, prn, t0S, naS);

        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    public static int IsPropertyWorthSHOWME(CompilerModule cm, InferenceSubject? subj, Property? prn, InterSymbol? t0S, InterSymbol? naS) =>
        SHOWMEPrimitive(cm, subj, prn, 0, t0S, naS);

    public static void CompilePropertySHOWME(CompilerModule cm, InferenceSubject? subj, Property? prn, InterSymbol? t0S, InterSymbol? naS) =>
        SHOWMEPrimitive(cm, subj, prn, 1, t0S, naS);

    public static int SHOWMEPrimitive(CompilerModule cm, InferenceSubject? subj, Property? prn, int comp, InterSymbol? t0S, InterSymbol? naS)
    {
        if (RTProperties.IsShownInIndex(cm, prn) == 0) return 0;
        if (RTProperties.CanBeCompiled(cm, prn) == 0) return 0;
        var parent = InferenceSubjects.NarrowestBroaderSubject(cm, subj);
        if (PropertyPermissions.Find(cm, subj, prn, 0) is not null &&
            PropertyPermissions.Find(cm, parent, prn, 1) is null)
        {
            if (comp != 0)
            {
                if (Properties.IsValueProperty(cm, prn) != 0) CompileValuePropertyShowme(cm, prn!, t0S);
                else CompileEitherOrPropertyShowme(cm, prn!, t0S, naS);
            }
            return 1;
        }
        return 0;
    }

    private static void CompileValuePropertyShowme(CompilerModule cm, Property prn, InterSymbol? t0S)
    {
        var K = ValueProperties.Kind(cm, prn);
        if (K is null) return;
        var KV = cm.Kinds.KValue;
        var requireNonzero = false;
        if (RTProperties.UsesNonTypesafe0(cm, prn) != 0 || KindsBehaviour.IsObject(cm.Kinds, K))
            requireNonzero = true;
        if (requireNonzero)
        {
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            var iname = Hierarchy.Find(cm, KitHierarchy.GpropertyHl);
            EmitCode.Call(cm, iname);
            EmitCode.Down(cm);
            RTKindIDs.EmitWeakIDAsVal(cm, cm.Kinds.KObject);
            EmitCode.ValSymbol(cm, KV, t0S);
            EmitCode.ValIname(cm, KV, RTProperties.Iname(cm, prn));
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
        }

        var T = Str.New();
        cm.Foundation.WriteTo(T, "%+W: ", prn.Name);
        EmitCode.Inv(cm, Primitives.PrintBip);
        EmitCode.Down(cm);
        EmitCode.ValText(cm, T);
        EmitCode.Up(cm);
        if (Quiddity.Kinds.Kinds.Eq(K, cm.Kinds.KText))
        {
            EmitCode.Inv(cm, Primitives.IfelseBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.EqBip);
            EmitCode.Down(cm);
            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.TextTyCompareHl));
            EmitCode.Down(cm);
            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.GpropertyHl));
            EmitCode.Down(cm);
            RTKindIDs.EmitWeakIDAsVal(cm, cm.Kinds.KObject);
            EmitCode.ValSymbol(cm, KV, t0S);
            EmitCode.ValIname(cm, KV, RTProperties.Iname(cm, prn));
            EmitCode.Up(cm);
            EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KitHierarchy.EmptyTextValueHl));
            EmitCode.Up(cm);
            EmitCode.ValNumber(cm, 0);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.PrintBip);
            EmitCode.Down(cm);
            EmitCode.ValText(cm, Str.Literal("none"));
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.PrintcharBip);
            EmitCode.Down(cm);
            EmitCode.ValNumber(cm, '"');
            EmitCode.Up(cm);
            PrintPropertyValue(cm, prn, K, t0S);
            EmitCode.Inv(cm, Primitives.PrintcharBip);
            EmitCode.Down(cm);
            EmitCode.ValNumber(cm, '"');
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        else
        {
            PrintPropertyValue(cm, prn, K, t0S);
        }
        EmitCode.Inv(cm, Primitives.PrintBip);
        EmitCode.Down(cm);
        EmitCode.ValText(cm, Str.Literal("\n"));
        EmitCode.Up(cm);

        if (requireNonzero)
        {
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
    }

    private static void PrintPropertyValue(CompilerModule cm, Property prn, Kind K, InterSymbol? t0S)
    {
        var KV = cm.Kinds.KValue;
        EmitCode.Inv(cm, Primitives.Indirect1vBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KV, RTKindConstructors.PrintingFnIname(cm, K));
        EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.GpropertyHl));
        EmitCode.Down(cm);
        RTKindIDs.EmitWeakIDAsVal(cm, cm.Kinds.KObject);
        EmitCode.ValSymbol(cm, KV, t0S);
        EmitCode.ValIname(cm, KV, RTProperties.Iname(cm, prn));
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    private static void CompileEitherOrPropertyShowme(CompilerModule cm, Property prn, InterSymbol? t0S, InterSymbol? naS)
    {
        var KV = cm.Kinds.KValue;
        var allow = prn;
        if (RTProperties.StoredInNegation(cm, prn) != 0)
            allow = EitherOrProperties.GetNegation(cm, prn);
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.AndBip);
        EmitCode.Down(cm);
        if (TargetVMs.DebugEnabled(Task.Vm(cm)))
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.AllowinshowmeHl));
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KV, RTProperties.Iname(cm, prn));
            EmitCode.Up(cm);
        }
        else
        {
            EmitCode.ValNumber(cm, 0);
        }
        EmitCode.TestIfSymbolHasProperty(cm, KV, t0S, prn);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);

        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.GtBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.PostincrementBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KV, naS);
        EmitCode.Up(cm);
        EmitCode.ValNumber(cm, 0);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.PrintBip);
        EmitCode.Down(cm);
        EmitCode.ValText(cm, Str.Literal(", "));
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        var T = Str.New();
        cm.Foundation.WriteTo(T, "%+W", prn.Name);
        EmitCode.Inv(cm, Primitives.PrintBip);
        EmitCode.Down(cm);
        EmitCode.ValText(cm, T);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }
}
