// Ported from Inform 7, if module: Chapter 4/Actions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>action_name</c>.</summary>
public sealed class ActionName : Allocated
{
    public ActionNamingData NamingData = new();
    public ActionSemantics Semantics = new();
    public Rulebook? CheckRules;
    public Rulebook? CarryOutRules;
    public Rulebook? ReportRules;
    public SharedVariableSet? ActionVariables;
    public CgLine? CommandParserGrammarProducingThis;
    public ActionCompilationData CompilationData = new();
}

public static partial class Actions
{
    public static ActionName? ActNew(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Actions__act_new");

    public static Rulebook? NewRulebook(CompilerModule cm, ActionName? an, int RB) =>
        throw Seam.NotPorted("Actions__new_rulebook");

    public static Rulebook? FragmentRulebook(CompilerModule cm, ActionName? an, Rulebook? rb) =>
        throw Seam.NotPorted("Actions__fragment_rulebook");

    public static Rulebook? DivertToAnotherActionsRulebook(CompilerModule cm, ActionName? newAn, Rulebook? oldRulebook) =>
        throw Seam.NotPorted("Actions__divert_to_another_actions_rulebook");

    public static int PlaceRule(CompilerModule cm, Rule? R, Rulebook? originalOwner, ref Rulebook? newOwner) =>
        throw Seam.NotPorted("Actions__place_rule");

    public static int RulePlacementNotify(CompilerModule cm, Rule? R, Rulebook? B, int side, Rule? refRule) =>
        throw Seam.NotPorted("Actions__rule_placement_notify");

    public static void AddGl(CompilerModule cm, ActionName? an, CgLine? cgl) =>
        throw Seam.NotPorted("Actions__add_gl");

    public static void RemoveAllCommandGrammar(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("Actions__remove_all_command_grammar");

    public static void Translates(CompilerModule cm, Wording W, ParseNode? p) =>
        throw Seam.NotPorted("Actions__translates");
}
