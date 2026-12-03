// Ported from Inform 7, if module: Chapter 4/Action Kinds.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public Kind? KActionName; // K_action_name
    public Kind? KStoredAction; // K_stored_action
    public Kind? KDescriptionOfAction; // K_description_of_action
}

public static partial class ARvalues
{
    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W) =>
        throw Seam.NotPorted("ARvalues__new_base_kind_notify");

    public static int ActionsTypecheckEquality(CompilerModule cm, Kind? K1, Kind? K2) =>
        throw Seam.NotPorted("ARvalues__actions_typecheck_equality");

    public static ParseNode? FromActionName(CompilerModule cm, ActionName? val) =>
        throw Seam.NotPorted("ARvalues__from_action_name");

    public static ActionName? ToActionName(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("ARvalues__to_action_name");

    public static ParseNode? FromActionPattern(CompilerModule cm, ActionPattern? val) =>
        throw Seam.NotPorted("ARvalues__from_action_pattern");

    public static ActionPattern? ToActionPattern(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("ARvalues__to_action_pattern");

    public static ExplicitAction? ToExplicitAction(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("ARvalues__to_explicit_action");

    public static ParseNode? FromNamedActionPattern(CompilerModule cm, NamedActionPattern? val) =>
        throw Seam.NotPorted("ARvalues__from_named_action_pattern");

    public static NamedActionPattern? ToNamedActionPattern(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("ARvalues__to_named_action_pattern");

    public static int CompareCONSTANT(CompilerModule cm, ParseNode? spec1, ParseNode? spec2, ref int rv) =>
        throw Seam.NotPorted("ARvalues__compare_CONSTANT");
}
