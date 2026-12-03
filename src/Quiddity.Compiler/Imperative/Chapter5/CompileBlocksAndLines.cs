// Ported from Inform 7, imperative module: Chapter 5/Compile Blocks and Lines.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public const int MaxComplexSayDepth = 32; // MAX_COMPLEX_SAY_DEPTH

    public int CompilingSingleLineBlock; // compiling_single_line_block
}

public static partial class CompileBlocksAndLines
{
    public static void FullDefinitionBody(CompilerModule cm, int statementCount, ParseNode? body, int allowImpliedNewlines) =>
        throw Seam.NotPorted("CompileBlocksAndLines__full_definition_body");

    public static int CodeBlock(CompilerModule cm, int statementCount, ParseNode? block, int topLevel, int allowImpliedNewlines, ref TextProvenance lastLoc) =>
        throw Seam.NotPorted("CompileBlocksAndLines__code_block");

    public static int CompilingSingleLineBlock(CompilerModule cm) =>
        throw Seam.NotPorted("CompileBlocksAndLines__compiling_single_line_block");

    public static int CodeLine(CompilerModule cm, int statementCount, ParseNode? p, int asSingleton, int allowImpliedNewlines, ref TextProvenance lastLoc) =>
        throw Seam.NotPorted("CompileBlocksAndLines__code_line");

    public static void CompileANow(CompilerModule cm, Wording XW) =>
        throw Seam.NotPorted("CompileBlocksAndLines__compile_a_now");

    public static void EvaluateInvocation(CompilerModule cm, ParseNode? p, int alreadyParsed, int vhm, int allowImpliedNewlines) =>
        throw Seam.NotPorted("CompileBlocksAndLines__evaluate_invocation");

    public static void VerifySayNodeList(CompilerModule cm, ParseNode? sayNodeList) =>
        throw Seam.NotPorted("CompileBlocksAndLines__verify_say_node_list");

    public static void AddSayConstructionToError(CompilerModule cm, int sspTok) =>
        throw Seam.NotPorted("CompileBlocksAndLines__add_say_construction_to_error");

    public static void AddScteList(CompilerModule cm, int sspTok, int listPos) =>
        throw Seam.NotPorted("CompileBlocksAndLines__add_scte_list");
}
