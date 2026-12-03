// Ported from Inform 7, runtime module: Chapter 5/Rules.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>rule_compilation_data</c>.</summary>
public sealed class RuleCompilationData
{
    public PackageRequest? RulePackage;
    public InterName? AnchorIname;
    public InterName? LocalIname;
    public InterName? ForeignIname;
    public InterName? ForeignResponseHandlerIname;
    public InterName? ShellFnAroundForeignIname;
    public Wording ItalicisedText;
    public ParseNode? WhereDeclared;
}

public sealed partial class RuntimeModule
{
    public Rule? RuleBeingCompiled; // rule_being_compiled
}

public static partial class RTRules
{
    public static RuleCompilationData? NewCompilationData(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("RTRules__new_compilation_data");

    public static PackageRequest? Package(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("RTRules__package");

    public static InterName? AnchorIname(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("RTRules__anchor_iname");

    public static int IsLocal(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("RTRules__is_local");

    public static int IsForeign(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("RTRules__is_foreign");

    public static InterName? LocalIname(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("RTRules__local_iname");

    public static InterName? ForeignIname(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("RTRules__foreign_iname");

    public static InterName? ShellIname(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("RTRules__shell_iname");

    public static InterName? ResponseHandlerIname(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("RTRules__response_handler_iname");

    public static InterName? Iname(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("RTRules__iname");

    public static void SetItalicisedIndexText(CompilerModule cm, Rule? R, Wording W) =>
        throw Seam.NotPorted("RTRules__set_italicised_index_text");

    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTRules__compile");

    public static Rule? RuleCurrentlyBeingCompiled(CompilerModule cm) =>
        throw Seam.NotPorted("RTRules__rule_currently_being_compiled");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTRules__compilation_agent");

    public static void AnnotateTimedRulesWithUsage(CompilerModule cm) =>
        throw Seam.NotPorted("RTRules__annotate_timed_rules_with_usage");

    public static int CompileConstraint(CompilerModule cm, Rule? R) =>
        throw Seam.NotPorted("RTRules__compile_constraint");

    public static int CompileTestHead(CompilerModule cm, IdBody? idb, Rule? R) =>
        throw Seam.NotPorted("RTRules__compile_test_head");

    public static void CompileTestTail(CompilerModule cm, IdBody? idb, Rule? R) =>
        throw Seam.NotPorted("RTRules__compile_test_tail");

    public static int ActionsCompileTestHead(CompilerModule cm, IdBody? idb, Rule? R, ref int tests) =>
        throw Seam.NotPorted("RTRules__actions_compile_test_head");

    public static int ActionsCompileTestTail(CompilerModule cm, IdBody? idb, Rule? R) =>
        throw Seam.NotPorted("RTRules__actions_compile_test_tail");
}
