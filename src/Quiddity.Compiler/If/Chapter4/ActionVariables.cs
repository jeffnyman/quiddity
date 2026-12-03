// Ported from Inform 7, if module: Chapter 4/Action Variables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public SharedVariableAccessList? AllNonemptyStackedActionVars; // all_nonempty_stacked_action_vars
}

public sealed partial class IFNonterminals
{
    private int ActionVariableC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_variable_NTMC");

    private int ActionVariableNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_variable_name_NTMC");
}

public static partial class ActionVariables
{
    public static int ActionsOfferedProperty(CompilerModule cm, Kind? K, ParseNode? owner, ParseNode? prop) =>
        throw Seam.NotPorted("ActionVariables__actions_offered_property");

    public static void New(CompilerModule cm, ActionName? an, Kind? K, Wording NW, Wording MW) =>
        throw Seam.NotPorted("ActionVariables__new");

    public static SharedVariable? ParseMatchClause(CompilerModule cm, ActionName? an, Wording W) =>
        throw Seam.NotPorted("ActionVariables__parse_match_clause");
}
