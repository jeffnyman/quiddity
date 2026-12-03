// Ported from Inform 7, runtime module: Chapter 7/Command Grammar Lines.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>cg_line_compilation_data</c>.</summary>
public sealed class CgLineCompilationData
{
    public PackageRequest? MetadataPackage;
    public InterName? XrefIname;
    public int SuppressCompilation;
    public InterName? CondTokenIname;
    public int CondTokenCompiled;
    public InterName? MistakeIname;
    public CgLine? NextWithAction;
    public CommandGrammar? BelongsToCg;
}

/// <summary>Upstream's <c>slash_gpr</c>.</summary>
public sealed class SlashGpr : Allocated
{
    public CgToken? FirstChoice;
    public CgToken? LastChoice;
    public InterName? SgprIname;
}

public static partial class RTCommandGrammarLines
{
    public static CgLineCompilationData? NewCompilationData(CompilerModule cm, CgLine? cg) =>
        throw Seam.NotPorted("RTCommandGrammarLines__new_compilation_data");

    public static int ListTakeOutOneWordGrammar(CompilerModule cm, CommandGrammar? cg) =>
        throw Seam.NotPorted("RTCommandGrammarLines__list_take_out_one_word_grammar");

    public static InterName? GetCondTokenIname(CompilerModule cm, CgLine? cgl) =>
        throw Seam.NotPorted("RTCommandGrammarLines__get_cond_token_iname");

    public static InterName? GetMistakeIname(CompilerModule cm, CgLine? cgl) =>
        throw Seam.NotPorted("RTCommandGrammarLines__get_mistake_iname");

    public static void ListAssertOwnership(CompilerModule cm, CommandGrammar? cg) =>
        throw Seam.NotPorted("RTCommandGrammarLines__list_assert_ownership");

    public static void ListWithActionAdd(CompilerModule cm, CgLine? listHead, CgLine? cgl) =>
        throw Seam.NotPorted("RTCommandGrammarLines__list_with_action_add");

    public static void CompileCgLine(CompilerModule cm, GprKit? kit, CgLine? cgl, int cgIs, int genuinelyVerbal) =>
        throw Seam.NotPorted("RTCommandGrammarLines__compile_cg_line");

    public static void CglCompileExtraTokenForMistake(CompilerModule cm, CgLine? cgl, int cgIs) =>
        throw Seam.NotPorted("RTCommandGrammarLines__cgl_compile_extra_token_for_mistake");

    public static void MistakeAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTCommandGrammarLines__mistake_agent");

    public static int CglCompileResultOfMistake(CompilerModule cm, GprKit? kit, CgLine? cgl) =>
        throw Seam.NotPorted("RTCommandGrammarLines__cgl_compile_result_of_mistake");

    public static void MistakeActionSub(CompilerModule cm) =>
        throw Seam.NotPorted("RTCommandGrammarLines__MistakeActionSub");

    public static void CglCompileExtraTokenForCondition(CompilerModule cm, GprKit? kit, CgLine? cgl, int cgIs) =>
        throw Seam.NotPorted("RTCommandGrammarLines__cgl_compile_extra_token_for_condition");

    public static void CondAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTCommandGrammarLines__cond_agent");

    public static InterName? Slash(CompilerModule cm, CgToken? fromToken, CgToken? toToken) =>
        throw Seam.NotPorted("RTCommandGrammarLines__slash");

    public static void SlashGPRAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTCommandGrammarLines__slash_GPR_agent");

    public static void CompileTokenRange(CompilerModule cm, GprKit? kit, CgToken? tokenFrom, CgToken? tokenTo, int cgIs, InterSymbol? groupWnS) =>
        throw Seam.NotPorted("RTCommandGrammarLines__compile_token_range");
}
