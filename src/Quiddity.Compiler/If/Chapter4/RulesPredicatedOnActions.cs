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
    public static ActionsRcdData? NewRcdData(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        throw Seam.NotPorted("ActionRules__new_rcd_data");

    public static int NewRcd(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        throw Seam.NotPorted("ActionRules__new_rcd");

    public static void SetAlwaysTestActor(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        throw Seam.NotPorted("ActionRules__set_always_test_actor");

    public static int GetAlwaysTestActor(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        throw Seam.NotPorted("ActionRules__get_always_test_actor");

    public static void ClearAlwaysTestActor(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        throw Seam.NotPorted("ActionRules__clear_always_test_actor");

    public static void SetNeverTestActor(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        throw Seam.NotPorted("ActionRules__set_never_test_actor");

    public static int GetNeverTestActor(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        throw Seam.NotPorted("ActionRules__get_never_test_actor");

    public static void SetMarkedForAnyone(CompilerModule cm, IdRuntimeContextData? idrcd, int to) =>
        throw Seam.NotPorted("ActionRules__set_marked_for_anyone");

    public static int GetMarkedForAnyone(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        throw Seam.NotPorted("ActionRules__get_marked_for_anyone");

    public static void SetAp(CompilerModule cm, IdRuntimeContextData? idrcd, ActionPattern? ap) =>
        throw Seam.NotPorted("ActionRules__set_ap");

    public static ActionPattern? GetAp(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        throw Seam.NotPorted("ActionRules__get_ap");

    public static int WithinActionContext(CompilerModule cm, IdRuntimeContextData? idrcd, ActionName? an) =>
        throw Seam.NotPorted("ActionRules__within_action_context");

    public static ActionName? RequiredAction(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        throw Seam.NotPorted("ActionRules__required_action");

    public static ActionName? RequiredActionForBooking(CompilerModule cm, Booking? br) =>
        throw Seam.NotPorted("ActionRules__required_action_for_booking");

    public static void SuppressActionTesting(CompilerModule cm, IdRuntimeContextData? idrcd) =>
        throw Seam.NotPorted("ActionRules__suppress_action_testing");
}
