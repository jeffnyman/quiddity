// Ported from Inform 7, imperative module: Chapter 3/Code Blocks.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>phrase_block</c>.</summary>
public sealed class PhraseBlock
{
    public ControlStructurePhrase? FromStructure;
    public ParseNode? BlockLocation;
    public ParseNode? SwitchVal;
    public InterSchema? TailSchema;
    public CsiState CompilationState = new();
    public int LabelFollowing;
}

/// <summary>Upstream's <c>block_stack</c>.</summary>
public sealed class BlockStack
{
    public int PbSp;
    public PhraseBlock[] PbStack = CArrays.New<PhraseBlock>(51);
}

public sealed partial class ImperativeModule
{
    public const int MaxBlockNesting = 50; // MAX_BLOCK_NESTING

    public BlockStack CurrentBlockStack = new(); // current_block_stack
    public PhraseBlock? BlockBeingCompiled; // block_being_compiled
    public PhraseBlock? BlockBeingOpened; // block_being_opened
    public int UniqueBreakageCount; // unique_breakage_count
}

public static partial class CodeBlocks
{
    public static void EmptyStack(CompilerModule cm) =>
        throw Seam.NotPorted("CodeBlocks__empty_stack");

    public static void PrepushStack(CompilerModule cm) =>
        throw Seam.NotPorted("CodeBlocks__prepush_stack");

    public static void PushStack(CompilerModule cm) =>
        throw Seam.NotPorted("CodeBlocks__push_stack");

    public static void PopStack(CompilerModule cm) =>
        throw Seam.NotPorted("CodeBlocks__pop_stack");

    public static void BeginCodeBlocks(CompilerModule cm) =>
        throw Seam.NotPorted("CodeBlocks__begin_code_blocks");

    public static void EndCodeBlocks(CompilerModule cm) =>
        throw Seam.NotPorted("CodeBlocks__end_code_blocks");

    public static void BeginningBlockPhrase(CompilerModule cm, ControlStructurePhrase? csp) =>
        throw Seam.NotPorted("CodeBlocks__beginning_block_phrase");

    public static int AttachBackSchema(CompilerModule cm, InterSchema? I, CsiState? CSIS) =>
        throw Seam.NotPorted("CodeBlocks__attach_back_schema");

    public static void OpenCodeBlock(CompilerModule cm) =>
        throw Seam.NotPorted("CodeBlocks__open_code_block");

    public static void DivideCodeBlock(CompilerModule cm) =>
        throw Seam.NotPorted("CodeBlocks__divide_code_block");

    public static void CloseCodeBlock(CompilerModule cm) =>
        throw Seam.NotPorted("CodeBlocks__close_code_block");

    public static int InsideALoopBody(CompilerModule cm) =>
        throw Seam.NotPorted("CodeBlocks__inside_a_loop_body");

    public static int CurrentBlockLevel(CompilerModule cm) =>
        throw Seam.NotPorted("CodeBlocks__current_block_level");

    public static WideText NameOfCurrentBlock(CompilerModule cm) =>
        throw Seam.NotPorted("CodeBlocks__name_of_current_block");

    public static ParseNode? StartOfCurrentBlock(CompilerModule cm) =>
        throw Seam.NotPorted("CodeBlocks__start_of_current_block");

    public static ParseNode? SwitchValue(CompilerModule cm) =>
        throw Seam.NotPorted("CodeBlocks__switch_value");

    public static void EmitBreak(CompilerModule cm) =>
        throw Seam.NotPorted("CodeBlocks__emit_break");

    public static void SetScopeToCurrentBlock(CompilerModule cm, LocalVariable? lvar) =>
        throw Seam.NotPorted("CodeBlocks__set_scope_to_current_block");

    public static void SetScopeToBlockAboutToOpen(CompilerModule cm, LocalVariable? lvar) =>
        throw Seam.NotPorted("CodeBlocks__set_scope_to_block_about_to_open");
}
