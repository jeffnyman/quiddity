// Ported from Inform 7, runtime module: Chapter 5/Rulebooks.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>rulebook_compilation_data</c>.</summary>
public sealed class RulebookCompilationData
{
    public int Translated;
    public TextStream? TranslatedName;
    public PackageRequest? RbPackage;
    public InterName? RbIdIname;
    public InterName? RbTranslatedIname;
    public InterName? VarsCreatorFnIname;
    public List<ParseNode>? PlacementList;
    public ParseNode? WhereDeclared;
}

/// <summary>Upstream's <c>nro_compilation_data</c>.</summary>
public sealed class NroCompilationData
{
    public PackageRequest? NroPackage;
    public InterName? NroIname;
    public int EquatedHl;
    public ParseNode? WhereDeclared;
}

public sealed partial class RuntimeNonterminals
{
    private int NotableRulebookOutcomesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_rulebook_outcomes_NTMC");
}

public static partial class RTRulebooks
{
    public static RulebookCompilationData? NewCompilationData(CompilerModule cm, Rulebook? B, PackageRequest? P) =>
        throw Seam.NotPorted("RTRulebooks__new_compilation_data");

    public static PackageRequest? Package(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("RTRulebooks__package");

    public static InterName? IdIname(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("RTRulebooks__id_iname");

    public static InterName? IdTranslated(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("RTRulebooks__id_translated");

    public static InterName? GetVarsCreatorIname(CompilerModule cm, Rulebook? B) =>
        throw Seam.NotPorted("RTRulebooks__get_vars_creator_iname");

    public static void AffectedByPlacement(CompilerModule cm, Rulebook? rb, ParseNode? where) =>
        throw Seam.NotPorted("RTRulebooks__affected_by_placement");

    public static void Translate(CompilerModule cm, Rulebook? rb, Wording W) =>
        throw Seam.NotPorted("RTRulebooks__translate");

    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTRulebooks__compile");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTRulebooks__compilation_agent");

    public static void Commentary(CompilerModule cm, BookingList? L) =>
        throw Seam.NotPorted("RTRulebooks__commentary");

    public static void RuleComment(CompilerModule cm, Rule? R, int index, int from) =>
        throw Seam.NotPorted("RTRulebooks__rule_comment");

    public static NroCompilationData? NewNroCompilationData(CompilerModule cm, NamedRulebookOutcome? nro) =>
        throw Seam.NotPorted("RTRulebooks__new_nro_compilation_data");

    public static PackageRequest? NroPackage(CompilerModule cm, NamedRulebookOutcome? nro) =>
        throw Seam.NotPorted("RTRulebooks__nro_package");

    public static InterName? NroIname(CompilerModule cm, NamedRulebookOutcome? nro) =>
        throw Seam.NotPorted("RTRulebooks__nro_iname");

    public static void CompileNros(CompilerModule cm) =>
        throw Seam.NotPorted("RTRulebooks__compile_nros");

    public static void NroCompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTRulebooks__nro_compilation_agent");

    public static InterName? DefaultOutcomeIname(CompilerModule cm) =>
        throw Seam.NotPorted("RTRulebooks__default_outcome_iname");

    public static void CompileDefaultOutcome(CompilerModule cm, Outcomes? outs) =>
        throw Seam.NotPorted("RTRulebooks__compile_default_outcome");

    public static void CompileOutcome(CompilerModule cm, NamedRulebookOutcome? nro) =>
        throw Seam.NotPorted("RTRulebooks__compile_outcome");

    public static void RulebookOutcomePrintingRule(CompilerModule cm) =>
        throw Seam.NotPorted("RTRulebooks__RulebookOutcomePrintingRule");
}
