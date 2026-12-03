// Ported from Inform 7, knowledge module: Chapter 2/Nonlocal Variables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>nonlocal_variable</c>.</summary>
public sealed class NonlocalVariable : Allocated
{
    public Wording Name;
    public Kind? NlvKind;
    public SharedVariable? Scope;
    public InferenceSubject? AsSubject;
    public InferenceSubject? AliasSubject;
    public int ConstantAtRunTime;
    public int SubstitutionMarker;
    public int VarIsBibliographic;
    public int VarIsAllowedToBeZero;
    public VariableCompilationData CompilationData = new();
    public ParseNode? NlvCreatedAt;
    public Wording VarDocumentationSymbol;
}

public sealed partial class KnowledgeModule
{
    public NonlocalVariable? TemporaryGlobalVar; // temporary_global_VAR
    public NonlocalVariable? InterNothingVar; // Inter_nothing_VAR
    public NonlocalVariable? CommandPromptVar; // command_prompt_VAR
    public NonlocalVariable? ParameterObjectVar; // parameter_object_VAR
    public NonlocalVariable? LatestNonlocalVariable; // latest_nonlocal_variable
    public int SubstitutionSessionId; // substitution_session_id
}

public sealed partial class KnowledgeNonterminals
{
    private int NotableVariablesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_variables_NTMC");
}

public static partial class NonlocalVariables
{
    public static NonlocalVariable? NewGlobal(CompilerModule cm, Wording W, Kind? K) =>
        throw Seam.NotPorted("NonlocalVariables__new_global");

    public static NonlocalVariable? ParseGlobal(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("NonlocalVariables__parse_global");

    public static NonlocalVariable? GetLatest(CompilerModule cm) =>
        throw Seam.NotPorted("NonlocalVariables__get_latest");

    public static NonlocalVariable? New(CompilerModule cm, Wording W, Kind? K, SharedVariable? shv) =>
        throw Seam.NotPorted("NonlocalVariables__new");

    public static NonlocalVariable? NothingPseudoVariable(CompilerModule cm) =>
        throw Seam.NotPorted("NonlocalVariables__nothing_pseudo_variable");

    public static NonlocalVariable? CommandPromptVariable(CompilerModule cm) =>
        throw Seam.NotPorted("NonlocalVariables__command_prompt_variable");

    public static NonlocalVariable? ParameterObjectVariable(CompilerModule cm) =>
        throw Seam.NotPorted("NonlocalVariables__parameter_object_variable");

    public static NonlocalVariable? TemporaryGlobalVariable(CompilerModule cm) =>
        throw Seam.NotPorted("NonlocalVariables__temporary_global_variable");

    public static void Log(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("NonlocalVariables__log");

    public static void Write(CompilerModule cm, TextStream? OUT, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("NonlocalVariables__write");

    public static void Translates(CompilerModule cm, Wording W, ParseNode? p2) =>
        throw Seam.NotPorted("NonlocalVariables__translates");

    public static InferenceSubject? ToSubject(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("NonlocalVariables__to_subject");

    public static int IsGlobal(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("NonlocalVariables__is_global");

    public static Kind? Kind(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("NonlocalVariables__kind");

    public static void AllowToBeZero(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("NonlocalVariables__allow_to_be_zero");

    public static void SetKind(CompilerModule cm, NonlocalVariable? nlv, Kind? K) =>
        throw Seam.NotPorted("NonlocalVariables__set_kind");

    public static Wording InitialValueAsPlainText(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("NonlocalVariables__initial_value_as_plain_text");

    public static void MakeConstant(CompilerModule cm, NonlocalVariable? nlv, int bib) =>
        throw Seam.NotPorted("NonlocalVariables__make_constant");

    public static int IsConstant(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("NonlocalVariables__is_constant");

    public static int MustBeConstant(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("NonlocalVariables__must_be_constant");

    public static void WarnAboutChange(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("NonlocalVariables__warn_about_change");

    public static ParseNode? SubstituteConstants(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("NonlocalVariables__substitute_constants");

    public static InferenceSubject? GetAlias(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("NonlocalVariables__get_alias");

    public static void SetAlias(CompilerModule cm, NonlocalVariable? nlv, InferenceSubject? infs) =>
        throw Seam.NotPorted("NonlocalVariables__set_alias");
}
