// Ported from Inform 7, if module: Chapter 4/Action Semantics.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>action_semantics</c>.</summary>
public sealed class ActionSemantics
{
    public int OutOfWorld;
    public int RequiresLight;
    public int MinParameters;
    public int MaxParameters;
    public int NounAccess;
    public int SecondAccess;
    public Kind? NounKind;
    public Kind? SecondKind;
}

public static partial class IfActionSemantics
{
    public static ActionSemantics? Default(CompilerModule cm) =>
        throw Seam.NotPorted("ActionSemantics__default");

    public static void GiveActionAnOptionalNoun(CompilerModule cm, ActionName? an, int acc, Kind? K) =>
        throw Seam.NotPorted("ActionSemantics__give_action_an_optional_noun");

    public static void GiveActionOneNoun(CompilerModule cm, ActionName? an, int acc, Kind? K) =>
        throw Seam.NotPorted("ActionSemantics__give_action_one_noun");

    public static void GiveActionTwoNouns(CompilerModule cm, ActionName? an, int acc1, Kind? K1, int acc2, Kind? K2) =>
        throw Seam.NotPorted("ActionSemantics__give_action_two_nouns");

    public static void MakeActionOutOfWorld(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionSemantics__make_action_out_of_world");

    public static void MakeActionRequireLight(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionSemantics__make_action_require_light");

    public static int CanHaveNoun(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionSemantics__can_have_noun");

    public static int CanHaveSecond(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionSemantics__can_have_second");

    public static int MustHaveNoun(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionSemantics__must_have_noun");

    public static int MustHaveSecond(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionSemantics__must_have_second");

    public static int MaxParameters(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionSemantics__max_parameters");

    public static int RequiresLight(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionSemantics__requires_light");

    public static int IsOutOfWorld(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionSemantics__is_out_of_world");

    public static int NounAccess(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionSemantics__noun_access");

    public static int SecondAccess(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionSemantics__second_access");

    public static Kind? KindOfNoun(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionSemantics__kind_of_noun");

    public static Kind? KindOfSecond(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionSemantics__kind_of_second");

    public static void CheckValidApplication(CompilerModule cm, ActionName? an, int nounsSupplied, ref Kind? nounKinds) =>
        throw Seam.NotPorted("ActionSemantics__check_valid_application");

    public static int CanBeCompiledInPastTense(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("ActionSemantics__can_be_compiled_in_past_tense");
}
