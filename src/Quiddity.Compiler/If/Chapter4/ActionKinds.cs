// Ported from Inform 7, if module: Chapter 4/Action Kinds.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

using KindsOps = Quiddity.Kinds.Kinds;
using NA = Quiddity.Compiler.Assertions.AssertionsNodeAnnotations;

public sealed partial class IFModule
{
    public Kind? KActionName; // K_action_name
    public Kind? KStoredAction; // K_stored_action
    public Kind? KDescriptionOfAction; // K_description_of_action
}

public static partial class ARvalues
{
    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W)
    {
        if (Str.EqWideString(name, "ACTION_NAME_TY"))
        {
            cm.If.KActionName = newBase;
            cm.Kinds.KActionName = newBase;
            return 1;
        }
        if (Str.EqWideString(name, "DESCRIPTION_OF_ACTION_TY"))
        {
            cm.If.KDescriptionOfAction = newBase;
            return 1;
        }
        if (Str.EqWideString(name, "STORED_ACTION_TY"))
        {
            cm.If.KStoredAction = newBase;
            cm.Kinds.KStoredAction = newBase;
            return 1;
        }
        return 0;
    }

    public static int ActionsTypecheckEquality(CompilerModule cm, Kind? K1, Kind? K2)
    {
        if (KindsOps.Eq(K1, cm.If.KStoredAction) && KindsOps.Eq(K2, cm.If.KDescriptionOfAction))
            return 1;
        return 0;
    }

    // Upstream's CONV_FROM macro.
    private static ParseNode ConvFrom<T>(CompilerModule cm, ObjectAnnotation<T> annot, T? val, Kind? K) where T : class
    {
        var spec = Node.New(cm.Syntax, (uint)CoreModule.ConstantNt);
        NA.KindOfValue.Set(spec, K);
        annot.Set(spec, val);
        return spec;
    }

    // Upstream's CONV_TO macro.
    private static T? ConvTo<T>(ObjectAnnotation<T> annot, ParseNode? spec) where T : class =>
        spec is null ? null : annot.Get(spec);

    public static ParseNode? FromActionName(CompilerModule cm, ActionName? val) =>
        ConvFrom(cm, NA.ConstantActionName, val, cm.If.KActionName);

    public static ActionName? ToActionName(CompilerModule cm, ParseNode? spec) =>
        ConvTo(NA.ConstantActionName, spec);

    public static ParseNode? FromActionPattern(CompilerModule cm, ActionPattern? val)
    {
        var failureCode = 0;
        var ea = ExplicitActions.FromActionPattern(cm, val, ref failureCode);
        if (ea is not null)
        {
            var spec = Node.New(cm.Syntax, (uint)CoreModule.ConstantNt);
            NA.KindOfValue.Set(spec, cm.If.KStoredAction);
            NA.ConstantExplicitAction.Set(spec, ea);
            return spec;
        }
        return ConvFrom(cm, NA.ConstantActionPattern, val, cm.If.KDescriptionOfAction);
    }

    public static ActionPattern? ToActionPattern(CompilerModule cm, ParseNode? spec) =>
        ConvTo(NA.ConstantActionPattern, spec);

    public static ExplicitAction? ToExplicitAction(CompilerModule cm, ParseNode? spec) =>
        ConvTo(NA.ConstantExplicitAction, spec);

    public static ParseNode? FromNamedActionPattern(CompilerModule cm, NamedActionPattern? val) =>
        ConvFrom(cm, NA.ConstantNamedActionPattern, val, cm.If.KDescriptionOfAction);

    public static NamedActionPattern? ToNamedActionPattern(CompilerModule cm, ParseNode? spec) =>
        ConvTo(NA.ConstantNamedActionPattern, spec);

    public static int CompareCONSTANT(CompilerModule cm, ParseNode? spec1, ParseNode? spec2, ref int rv)
    {
        var K = NA.KindOfValue.Get(spec1);
        if (KindsOps.Eq(K, cm.If.KActionName))
        {
            if (ToActionName(cm, spec1) == ToActionName(cm, spec2))
                rv = 1;
            // Upstream overwrites the result unconditionally here.
            rv = 0;
            return 1;
        }
        return 0;
    }
}
