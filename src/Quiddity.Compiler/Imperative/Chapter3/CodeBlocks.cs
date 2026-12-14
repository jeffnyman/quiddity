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
    public static void EmptyStack(CompilerModule cm)
    {
        var im = cm.Imperative;
        im.CurrentBlockStack.PbSp = 0;
        im.BlockBeingCompiled = null;
        im.BlockBeingOpened = null;
    }

    public static void PrepushStack(CompilerModule cm)
    {
        var im = cm.Imperative;
        im.BlockBeingOpened = im.CurrentBlockStack.PbStack[im.CurrentBlockStack.PbSp];
    }

    public static void PushStack(CompilerModule cm)
    {
        var im = cm.Imperative;
        im.CurrentBlockStack.PbSp++;
        im.BlockBeingCompiled = im.BlockBeingOpened;
        im.BlockBeingOpened = null;
    }

    public static void PopStack(CompilerModule cm)
    {
        var im = cm.Imperative;
        im.CurrentBlockStack.PbSp--;
        if (im.CurrentBlockStack.PbSp > 0)
            im.BlockBeingCompiled = im.CurrentBlockStack.PbStack[im.CurrentBlockStack.PbSp - 1];
        else
            im.BlockBeingCompiled = null;
        im.BlockBeingOpened = null;
    }

    public static void BeginCodeBlocks(CompilerModule cm)
    {
        if (Frames.CurrentStackFrame(cm) is null)
            InternalErrorException.Raise("tried to use blocks outside stack frame", "inform7/imperative-module/Chapter 3/Code Blocks.w", 100);
        if (cm.Imperative.BlockBeingCompiled is not null)
            InternalErrorException.Raise("tried to begin block stack already in use", "inform7/imperative-module/Chapter 3/Code Blocks.w", 102);
        EmptyStack(cm);
        cm.Foundation.LogIf(ImperativeModule.LocalVariablesDa, "Block stack now active\n");
    }

    public static void EndCodeBlocks(CompilerModule cm)
    {
        var im = cm.Imperative;
        while (im.BlockBeingCompiled is not null)
        {
            cm.Syntax.CurrentSentence = im.BlockBeingCompiled.BlockLocation;
            PopStack(cm);
        }
        im.BlockBeingCompiled = null;
        cm.Foundation.LogIf(ImperativeModule.LocalVariablesDa, "Block stack now inactive\n");
    }

    public static void BeginningBlockPhrase(CompilerModule cm, ControlStructurePhrase? csp)
    {
        var im = cm.Imperative;
        if (im.CurrentBlockStack.PbSp == ImperativeModule.MaxBlockNesting)
        {
            if (cm.Foundation.Errors.ProblemCount == 0) InternalErrorException.Raise("block stack overflow", "inform7/imperative-module/Chapter 3/Code Blocks.w", 135);
            PopStack(cm);
        }
        PrepushStack(cm);
        var opened = im.BlockBeingOpened;
        if (opened is not null)
        {
            opened.SwitchVal = null;
            opened.TailSchema = null;
            opened.BlockLocation = cm.Syntax.CurrentSentence;
            opened.FromStructure = csp;
            opened.LabelFollowing = -1;
        }
    }

    public static int AttachBackSchema(CompilerModule cm, InterSchema? I, CsiState? CSIS)
    {
        var opened = cm.Imperative.BlockBeingOpened;
        if (opened is not null)
        {
            opened.SwitchVal = null;
            if (Invocations.GetNoTokens(cm, CSIS!.Inv) > 0)
                opened.SwitchVal = CSIS.Tokens!.TokenVals[0];
            opened.TailSchema = I;
            // Upstream copies the state structure by value.
            var copy = new CsiState
            {
                WhereFrom = CSIS.WhereFrom,
                VH = CSIS.VH,
                Idb = CSIS.Idb,
                Inv = CSIS.Inv,
                Tokens = CSIS.Tokens,
            };
            System.Array.Copy(CSIS.MyVars, copy.MyVars, copy.MyVars.Length);
            opened.CompilationState = copy;
            return 1;
        }
        return 0;
    }

    public static void OpenCodeBlock(CompilerModule cm)
    {
        var im = cm.Imperative;
        if (im.CurrentBlockStack.PbSp != ImperativeModule.MaxBlockNesting) PushStack(cm);
        cm.Foundation.LogIf(ImperativeModule.LocalVariablesDa, "Start of block level %d\n", im.CurrentBlockStack.PbSp);
    }

    public static void DivideCodeBlock(CompilerModule cm)
    {
        var im = cm.Imperative;
        if (im.BlockBeingCompiled is null) return;
        cm.Foundation.LogIf(ImperativeModule.LocalVariablesDa, "Division in block level %d\n", im.CurrentBlockStack.PbSp);
        LocalVariableSlates.EndScope(cm, im.CurrentBlockStack.PbSp);
    }

    public static void CloseCodeBlock(CompilerModule cm)
    {
        var im = cm.Imperative;
        var block = im.BlockBeingCompiled;
        if (block is null) return;
        if (block.LabelFollowing >= 0)
        {
            var TL = Str.New();
            cm.Foundation.WriteTo(TL, ".loop_break_%d", block.LabelFollowing);
            EmitCode.PlaceLabel(cm, EmitCode.ReserveLabel(cm, TL));
        }

        cm.Foundation.LogIf(ImperativeModule.LocalVariablesDa, "End of block level %d\n", im.CurrentBlockStack.PbSp);
        LocalVariableSlates.EndScope(cm, im.CurrentBlockStack.PbSp);
        CSIInline.CsiInlineBack(cm, block.TailSchema, block.CompilationState);
        PopStack(cm);
    }

    public static int InsideALoopBody(CompilerModule cm)
    {
        var bs = cm.Imperative.CurrentBlockStack;
        for (int i = bs.PbSp - 1; i >= 0; i--)
            if (ControlStructures.IsALoop(bs.PbStack[i].FromStructure))
                return 1;
        return 0;
    }

    public static int CurrentBlockLevel(CompilerModule cm) => cm.Imperative.CurrentBlockStack.PbSp;

    public static WideText NameOfCurrentBlock(CompilerModule cm)
    {
        var block = cm.Imperative.BlockBeingCompiled;
        if (block is null) return default;
        return WideText.FromString(ControlStructures.Incipit(block.FromStructure));
    }

    public static ParseNode? StartOfCurrentBlock(CompilerModule cm) =>
        cm.Imperative.BlockBeingCompiled?.BlockLocation;

    public static ParseNode? SwitchValue(CompilerModule cm) =>
        cm.Imperative.BlockBeingCompiled?.SwitchVal;

    public static void EmitBreak(CompilerModule cm)
    {
        var im = cm.Imperative;
        var bs = im.CurrentBlockStack;
        for (int i = bs.PbSp - 1; i >= 0; i--)
            if (ControlStructures.PermitsBreak(cm.Supervisor, bs.PbStack[i].FromStructure))
            {
                if (bs.PbStack[i].LabelFollowing == -1)
                    bs.PbStack[i].LabelFollowing = im.UniqueBreakageCount++;
                EmitCode.Inv(cm, Primitives.JumpBip);
                EmitCode.Down(cm);
                var TL = Str.New();
                cm.Foundation.WriteTo(TL, ".loop_break_%d", bs.PbStack[i].LabelFollowing);
                EmitCode.Lab(cm, EmitCode.ReserveLabel(cm, TL));
                EmitCode.Up(cm);
                return;
            }
        InternalErrorException.Raise("not inside a loop block", "inform7/imperative-module/Chapter 3/Code Blocks.w", 268);
    }

    public static void SetScopeToCurrentBlock(CompilerModule cm, LocalVariable? lvar)
    {
        if (Frames.CurrentStackFrame(cm) is not null)
            LocalVariableSlates.SetScopeTo(cm, lvar, cm.Imperative.CurrentBlockStack.PbSp);
    }

    public static void SetScopeToBlockAboutToOpen(CompilerModule cm, LocalVariable? lvar)
    {
        if (Frames.CurrentStackFrame(cm) is not null)
            LocalVariableSlates.SetScopeTo(cm, lvar, cm.Imperative.CurrentBlockStack.PbSp + 1);
    }
}
