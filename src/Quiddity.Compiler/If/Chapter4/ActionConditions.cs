// Ported from Inform 7, if module: Chapter 4/Action Conditions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public static partial class AConditions
{
    public static ParseNode? NewActionTESTVALUE(CompilerModule cm, ActionPattern? ap, Wording W) =>
        throw Seam.NotPorted("AConditions__new_action_TEST_VALUE");

    public static ParseNode? NewPastActionTESTVALUE(CompilerModule cm, ActionPattern? ap, Wording W) =>
        throw Seam.NotPorted("AConditions__new_past_action_TEST_VALUE");

    public static int IsActionTESTVALUE(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("AConditions__is_action_TEST_VALUE");

    public static ParseNode? GerundFromTESTVALUE(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("AConditions__gerund_from_TEST_VALUE");

    public static ActionPattern? PatternFromActionTESTVALUE(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("AConditions__pattern_from_action_TEST_VALUE");

    public static int CompileCondition(CompilerModule cm, ValueHolster? VH, ParseNode? spec) =>
        throw Seam.NotPorted("AConditions__compile_condition");
}
