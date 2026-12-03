// Ported from Inform 7, if module: Chapter 4/Action Patterns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>action_pattern</c>.</summary>
public sealed class ActionPattern
{
    public Wording TextOfPattern;
    public ActionNameList? ActionList;
    public Kind? ParameterKind;
    public ApClause? ApClauses;
    public TimePeriod? Duration;
}

public static partial class ActionPatterns
{
    public static ActionPattern? New(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("ActionPatterns__new");

    public static void Log(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("ActionPatterns__log");

    public static void Write(CompilerModule cm, TextStream? OUT, ActionPattern? ap) =>
        throw Seam.NotPorted("ActionPatterns__write");

    public static ActionPattern? ParseActionBased(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("ActionPatterns__parse_action_based");

    public static ActionPattern? ParseParametric(CompilerModule cm, Wording W, Kind? K) =>
        throw Seam.NotPorted("ActionPatterns__parse_parametric");

    public static int InvolvesActions(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("ActionPatterns__involves_actions");

    public static int CoversAction(CompilerModule cm, ActionPattern? ap, ActionName? an) =>
        throw Seam.NotPorted("ActionPatterns__covers_action");

    public static ActionName? SinglePositiveAction(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("ActionPatterns__single_positive_action");

    public static int IsNamed(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("ActionPatterns__is_named");

    public static void SuppressActionTesting(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("ActionPatterns__suppress_action_testing");

    public static int RefersToPast(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("ActionPatterns__refers_to_past");

    public static void ConvertToPresentTense(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("ActionPatterns__convert_to_present_tense");

    public static int MakesCallings(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("ActionPatterns__makes_callings");

    public static int CompareSpecificity(CompilerModule cm, ActionPattern? ap1, ActionPattern? ap2) =>
        throw Seam.NotPorted("ActionPatterns__compare_specificity");
}
