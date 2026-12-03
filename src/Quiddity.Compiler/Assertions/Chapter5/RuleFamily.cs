// Ported from Inform 7, assertions module: Chapter 5/Rule Family.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>rule_family_data</c>.</summary>
public sealed class RuleFamilyData : Allocated
{
    public Wording UsagePreamble;
    public Wording PrunedStem;
    public Wording ConstantName;
    public Wording PrewhileApplicability;
    public Wording Applicability;
    public Wording Whenwhile;
    public ParseNode? DuringSpec;
    public int NotInRulebook;
    public Rule? Defines;
    public Rulebook? OwningRulebook;
    public int OwningRulebookPlacement;
    public int PermitAllOutcomes;
    public object?[] FeatureRfd = new object?[32];
}

public sealed partial class AssertionsModule
{
    public const int TraverseForRuleFilingSmft = 5; // TRAVERSE_FOR_RULE_FILING_SMFT

    public ImperativeDefnFamily? RuleIdf; // rule_idf
    public int NapProblemExplained; // NAP_problem_explained
    public int IssuingAnlProblem; // issuing_ANL_problem
    public int DefectiveAnlClauses; // defective_ANL_clauses
}

public sealed partial class AssertionsNonterminals
{
    private int RulePreambleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("rule_preamble_NTMC");

    private int RulePreambleFineC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("rule_preamble_fine_NTMC");

    private int RulePreambleFinerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("rule_preamble_finer_NTMC");

    private int RulebookStemEmbellishedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("rulebook_stem_embellished_NTMC");

    private int RulebookBudC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("rulebook_bud_NTMC");

    private int UnrecognisedRuleStemDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("unrecognised_rule_stem_diagnosis_NTMC");

    private int ParametricProblemDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("parametric_problem_diagnosis_NTMC");

    private int ActionProblemDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_problem_diagnosis_NTMC");

    private int ActionWhenDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("action_when_diagnosis_NTMC");

    private int AnlDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("anl_diagnosis_NTMC");

    private int AnlInnerDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("anl_inner_diagnosis_NTMC");

    private int AnlTailDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("anl_tail_diagnosis_NTMC");

    private int AnlEntryDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("anl_entry_diagnosis_NTMC");
}

public static partial class RuleFamily
{
    public static void CreateFamily(CompilerModule cm) =>
        throw Seam.NotPorted("RuleFamily__create_family");

    public static RuleFamilyData? NewData(CompilerModule cm) =>
        throw Seam.NotPorted("RuleFamily__new_data");

    public static void Identify(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id) =>
        throw Seam.NotPorted("RuleFamily__identify");

    public static void Assess(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id) =>
        throw Seam.NotPorted("RuleFamily__assess");

    public static void GivenBody(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id) =>
        throw Seam.NotPorted("RuleFamily__given_body");

    public static int OutcomeRestrictionsWaived(CompilerModule cm) =>
        throw Seam.NotPorted("RuleFamily__outcome_restrictions_waived");

    public static void AssessmentComplete(CompilerModule cm, ImperativeDefnFamily? self) =>
        throw Seam.NotPorted("RuleFamily__assessment_complete");

    public static void VisitToParsePlacements(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("RuleFamily__visit_to_parse_placements");

    public static void ToRcd(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id, IdRuntimeContextData? rcd) =>
        throw Seam.NotPorted("RuleFamily__to_rcd");

    public static void Compile(CompilerModule cm, ImperativeDefnFamily? self, ref int totalPhrasesCompiled, int totalPhrasesToCompile) =>
        throw Seam.NotPorted("RuleFamily__compile");

    public static Wording GetPrewhileText(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("RuleFamily__get_prewhile_text");

    public static int GetRulebookPlacement(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("RuleFamily__get_rulebook_placement");

    public static Rulebook? GetRulebook(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("RuleFamily__get_rulebook");

    public static void SetRulebook(CompilerModule cm, ImperativeDefn? id, Rulebook? rb) =>
        throw Seam.NotPorted("RuleFamily__set_rulebook");

    public static int AllowsRuleOnly(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id) =>
        throw Seam.NotPorted("RuleFamily__allows_rule_only");
}
