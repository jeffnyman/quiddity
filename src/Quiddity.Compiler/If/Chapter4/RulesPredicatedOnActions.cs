// Ported from Inform 7, if module: Chapter 4/Rules Predicated on Actions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>actions_rcd_data</c>.</summary>
public sealed class ActionsRcdData : Allocated
{
    public int AlwaysTestActor;
    public int NeverTestActor;
    public int MarkedForAnyone;
}

public static partial class ActionRules
{
    // Upstream's RCD_FEATURE_DATA(actions, idrcd).
    private static ActionsRcdData? Data(CompilerModule cm, IdRuntimeContextData idrcd) =>
        (ActionsRcdData?)idrcd.FeatureRcd[cm.If.ActionsFeature!.AllocationId];

    public static ActionsRcdData? NewRcdData(CompilerModule cm, IdRuntimeContextData? idrcd)
    {
        var ard = cm.Foundation.Memory.Create<ActionsRcdData>();
        ard.AlwaysTestActor = 0;
        ard.NeverTestActor = 0;
        ard.MarkedForAnyone = 0;
        return ard;
    }

    public static int NewRcd(CompilerModule cm, IdRuntimeContextData? idrcd)
    {
        idrcd!.FeatureRcd[cm.If.ActionsFeature!.AllocationId] = NewRcdData(cm, idrcd);
        return 0;
    }

    public static void SetAlwaysTestActor(CompilerModule cm, IdRuntimeContextData? idrcd)
    {
        var arcd = Data(cm, idrcd!);
        if (arcd is not null) arcd.AlwaysTestActor = 1;
    }

    public static int GetAlwaysTestActor(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        Data(cm, idrcd!) is { } arcd ? arcd.AlwaysTestActor : 0;

    public static void ClearAlwaysTestActor(CompilerModule cm, IdRuntimeContextData? idrcd)
    {
        var arcd = Data(cm, idrcd!);
        if (arcd is not null) arcd.AlwaysTestActor = 0;
    }

    public static void SetNeverTestActor(CompilerModule cm, IdRuntimeContextData? idrcd)
    {
        var arcd = Data(cm, idrcd!);
        if (arcd is not null) arcd.NeverTestActor = 1;
    }

    public static int GetNeverTestActor(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        Data(cm, idrcd!) is { } arcd ? arcd.NeverTestActor : 1;

    public static void SetMarkedForAnyone(CompilerModule cm, IdRuntimeContextData? idrcd, int to)
    {
        var arcd = Data(cm, idrcd!);
        if (arcd is not null) arcd.MarkedForAnyone = to;
    }

    public static int GetMarkedForAnyone(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        Data(cm, idrcd!) is { } arcd ? arcd.MarkedForAnyone : 0;

    public static void SetAp(CompilerModule cm, IdRuntimeContextData? idrcd, ActionPattern? ap)
    {
        if (idrcd is not null) idrcd.Ap = ap;
    }

    public static ActionPattern? GetAp(CompilerModule cm, IdRuntimeContextData? idrcd) => idrcd?.Ap;

    public static int WithinActionContext(CompilerModule cm, IdRuntimeContextData? idrcd, ActionName? an)
    {
        if (idrcd is null) return 0;
        var arcd = Data(cm, idrcd);
        if (arcd is not null) return ActionPatterns.CoversAction(cm, idrcd.Ap, an);
        return 0;
    }

    public static ActionName? RequiredAction(CompilerModule cm, IdRuntimeContextData? idrcd)
    {
        if (idrcd is null) return null;
        var arcd = Data(cm, idrcd);
        if (arcd is not null && idrcd.Ap is not null) return ActionPatterns.SinglePositiveAction(cm, idrcd.Ap);
        return null;
    }

    public static ActionName? RequiredActionForBooking(CompilerModule cm, Booking? br)
    {
        var id = Rules.GetImperativeDefinition(cm, br!.RuleBeingBooked);
        if (id is not null) return RequiredAction(cm, id.BodyOfDefn!.RuntimeContextData);
        return null;
    }

    public static void SuppressActionTesting(CompilerModule cm, IdRuntimeContextData? idrcd)
    {
        if (idrcd!.Ap is not null) ActionPatterns.SuppressActionTesting(cm, idrcd.Ap);
    }
}
