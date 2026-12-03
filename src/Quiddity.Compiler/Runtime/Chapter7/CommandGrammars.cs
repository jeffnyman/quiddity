// Ported from Inform 7, runtime module: Chapter 7/Command Grammars.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>cg_compilation_data</c>.</summary>
public sealed class CgCompilationData
{
    public PackageRequest? CgPackage;
    public InterName? CgTokenIname;
    public InterName? PropertyGPRFnIname;
    public TextStream? CGISTOKENIdentifier;
    public InterName? ConsultFnIname;
}

public static partial class RTCommandGrammars
{
    public static void CompileGenericConstants(CompilerModule cm) =>
        throw Seam.NotPorted("RTCommandGrammars__compile_generic_constants");

    public static void CompileNonGenericConstants(CompilerModule cm) =>
        throw Seam.NotPorted("RTCommandGrammars__compile_non_generic_constants");

    public static InterName? InameForI6ParserToken(CompilerModule cm, CgToken? cgt) =>
        throw Seam.NotPorted("RTCommandGrammars__iname_for_I6_parser_token");

    public static InterName? GrammarConstant(CompilerModule cm, int N, int V) =>
        throw Seam.NotPorted("RTCommandGrammars__grammar_constant");

    public static CgCompilationData? NewCompilationData(CompilerModule cm, CommandGrammar? cg) =>
        throw Seam.NotPorted("RTCommandGrammars__new_compilation_data");

    public static PackageRequest? Package(CompilerModule cm, CommandGrammar? cg) =>
        throw Seam.NotPorted("RTCommandGrammars__package");

    public static InterName? GetPropertyGPRFnIname(CompilerModule cm, CommandGrammar? cg) =>
        throw Seam.NotPorted("RTCommandGrammars__get_property_GPR_fn_iname");

    public static InterName? GetCgTokenIname(CompilerModule cm, CommandGrammar? cg) =>
        throw Seam.NotPorted("RTCommandGrammars__get_cg_token_iname");

    public static void SetCGISTOKENIdentifier(CompilerModule cm, CommandGrammar? cg, Wording W) =>
        throw Seam.NotPorted("RTCommandGrammars__set_CG_IS_TOKEN_identifier");

    public static InterName? GetConsultFnIname(CompilerModule cm, CommandGrammar? cg) =>
        throw Seam.NotPorted("RTCommandGrammars__get_consult_fn_iname");

    public static void CompileAll(CompilerModule cm) =>
        throw Seam.NotPorted("RTCommandGrammars__compile_all");

    public static void TokenAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTCommandGrammars__token_agent");

    public static void CommandAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTCommandGrammars__command_agent");

    public static void ConsultAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTCommandGrammars__consult_agent");

    public static void PropertyAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTCommandGrammars__property_agent");

    public static void CompileForValueGPR(CompilerModule cm, GprKit? kit, CommandGrammar? cg) =>
        throw Seam.NotPorted("RTCommandGrammars__compile_for_value_GPR");

    public static void CompileForSubjectGPR(CompilerModule cm, GprKit? kit, CommandGrammar? cg) =>
        throw Seam.NotPorted("RTCommandGrammars__compile_for_subject_GPR");

    public static void CompileGeneral(CompilerModule cm, GprKit? kit, CommandGrammar? cg) =>
        throw Seam.NotPorted("RTCommandGrammars__compile_general");
}
