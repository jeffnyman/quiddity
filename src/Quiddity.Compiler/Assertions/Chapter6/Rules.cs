// Ported from Inform 7, assertions module: Chapter 6/Rules.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>rule_response</c>.</summary>
public sealed class RuleResponse
{
    public ResponseMessage? Message;
    public ParseNode? Used;
    public Wording Content;
}

/// <summary>Upstream's <c>rule</c>.</summary>
public sealed class Rule : Allocated
{
    public Wording Name;
    public Kind? KindOfRule;
    public Rulebook? KindOfRuleSetFrom;
    public ImperativeDefn? DefnAsI7Source;
    public SharedVariableAccessList? VariablesVisibleInDefinition;
    public TextStream? DefnAsInterFunction;
    public Booking? AutomaticBooking;
    public List<object>? ApplicabilityConstraints;
    public int AllowsResponses;
    public RuleResponse[] Responses = CArrays.New<RuleResponse>(26);
    public RuleCompilationData CompilationData = new();
}

/// <summary>Upstream's <c>applicability_constraint</c>.</summary>
public sealed class ApplicabilityConstraint : Allocated
{
    public Wording TextOfCondition;
    public int SenseOfApplicability;
    public Rule? SubstitutedRule;
    public ParseNode? WhereImposed;
}

public sealed partial class AssertionsModule
{
    public int PmRuleWithCommaIssuedAt = -1; // PM_RuleWithComma_issued_at
    public SharedVariableAccessList? AllActionProcessingVars; // all_action_processing_vars
}

public sealed partial class AssertionsNonterminals
{
    private int RuleNameFormalC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("rule_name_formal_NTMC");

    private int RuleNameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("rule_name_NTMR");
}

public static partial class Rules
{
    public static Rule? Obtain(CompilerModule cm, Wording W, int allowResponses) =>
        throw Seam.NotPorted("Rules__obtain");

    public static int VetName(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Rules__vet_name");

    public static void RegisterName(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("Rules__register_name");

    public static Rule? ByName(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Rules__by_name");

    public static void SetKindFrom(CompilerModule cm, Rule? R, Rulebook? RB) =>
        throw Seam.NotPorted("Rules__set_kind_from");

    public static Kind? ToKind(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("Rules__to_kind");

    public static void SetImperativeDefinition(CompilerModule cm, Rule? R, ImperativeDefn? id) =>
        throw Seam.NotPorted("Rules__set_imperative_definition");

    public static ImperativeDefn? GetImperativeDefinition(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("Rules__get_imperative_definition");

    public static void PutVariablesInScope(CompilerModule cm, Rule? R, SharedVariableAccessList? access) =>
        throw Seam.NotPorted("Rules__put_variables_in_scope");

    public static void PutActionVariablesInScope(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("Rules__put_action_variables_in_scope");

    public static SharedVariableAccessList? AllActionProcessingVariables(CompilerModule cm) =>
        throw Seam.NotPorted("Rules__all_action_processing_variables");

    public static void DeclareInterRule(CompilerModule cm, Wording W, Wording FW) =>
        throw Seam.NotPorted("Rules__declare_Inter_rule");

    public static void Log(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("Rules__log");

    public static int Eq(CompilerModule cm, Rule? R1, Rule? R2) =>
        throw Seam.NotPorted("Rules__eq");

    public static int Defined(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("Rules__defined");

    public static int Cmp(CompilerModule cm, Rule? R1, Rule? R2, int logThis) =>
        throw Seam.NotPorted("Rules__cmp");

    public static void ImposeConstraint(CompilerModule cm, Rule? S, Rule? R, Wording W, int sense) =>
        throw Seam.NotPorted("Rules__impose_constraint");

    public static void CheckConstraintsAreTypesafe(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("Rules__check_constraints_are_typesafe");

    public static void RequestAutomaticPlacement(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("Rules__request_automatic_placement");

    public static void SetAlwaysTestActor(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("Rules__set_always_test_actor");

    public static void SetNeverTestActor(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("Rules__set_never_test_actor");

    public static void SetMarkedForAnyone(CompilerModule cm, Rule? R, int to) =>
        throw Seam.NotPorted("Rules__set_marked_for_anyone");

    public static void SuppressActionTesting(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("Rules__suppress_action_testing");

    public static void CopyActorTestFlags(CompilerModule cm, Rule? rTo, Rule? rFrom) =>
        throw Seam.NotPorted("Rules__copy_actor_test_flags");

    public static int RuleAllowsResponses(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("Rules__rule_allows_responses");

    public static RuleResponse? NewRuleResponse(CompilerModule cm) =>
        throw Seam.NotPorted("Rules__new_rule_response");

    public static Wording GetResponseReplacementWording(CompilerModule cm, Rule? R, int code) =>
        throw Seam.NotPorted("Rules__get_response_replacement_wording");

    public static ParseNode? GetResponseSentence(CompilerModule cm, Rule? R, int code) =>
        throw Seam.NotPorted("Rules__get_response_sentence");

    public static void SetResponse(CompilerModule cm, Rule? R, int code, ResponseMessage? resp) =>
        throw Seam.NotPorted("Rules__set_response");

    public static ResponseMessage? GetResponse(CompilerModule cm, Rule? R, int code) =>
        throw Seam.NotPorted("Rules__get_response");

    public static void NowRuleNeedsResponse(CompilerModule cm, Rule? R, int code, Wording W) =>
        throw Seam.NotPorted("Rules__now_rule_needs_response");

    public static void CheckResponseUsages(CompilerModule cm) =>
        throw Seam.NotPorted("Rules__check_response_usages");
}
