// Ported from Inform 7, inter/pipeline-module: Chapter 3/Resolve Conditional Compilation Stage.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Pipeline;

/// <summary>
/// The <c>resolve-conditional-compilation</c> stage, which removes the splats for
/// <c>#Ifdef</c> and its kin, keeping only the material they select (upstream's
/// <c>ResolveConditionalsStage::</c>).
/// </summary>
public static class ResolveConditionalsStage
{
    public static void CreatePipelineStage(PipelineModule m)
    {
        ParsingPipelines.NewStage(m, "resolve-conditional-compilation", Run, ParsingPipelines.NoStageArg, false);
    }

    public static bool Run(PipelineStep step)
    {
        Resolve(step.Pipeline.Module, step.Ephemera.Tree!);
        return true;
    }

    private const int MaxCcStackSize = 32;

    /// <summary>Upstream's <c>rcc_state</c>.</summary>
    private sealed class RccState
    {
        public PipelineModule Module = null!;
        public Dict I6LevelSymbols = null!;
        public readonly bool[] CcStack = new bool[MaxCcStackSize];
        public int CcSp;
    }

    public static void Resolve(PipelineModule m, InterTree I)
    {
        var errors = m.Building.Schemas.Errors;
        var state = new RccState { Module = m, I6LevelSymbols = Dictionaries.New(1024, true), CcSp = 0 };
        InterTree.Traverse(I, Visitor, state, null, 0);
        if (state.CcSp != 0)
            errors.Issue("conditional compilation wrongly structured: not enough #endif", null);
        errors.ClearCurrentLocation();
    }

    private static void Visitor(InterTree I, InterTreeNode P, object? vState)
    {
        var state = (RccState)vState!;
        var m = state.Module;
        var f = m.Foundation;
        var errors = m.Building.Schemas.Errors;
        var da = m.ResolvingConditionalCompilationDA;
        var compileThis = true;
        for (var i = 0; i < state.CcSp; i++) if (!state.CcStack[i]) compileThis = false;
        if (Inode.Is(P, InterInstruction.SplatIst))
        {
            errors.SetCurrentLocationNearSplat(P);
            var S = SplatInstruction.Splatter(P);
            switch (SplatInstruction.Plm(P))
            {
                case SplatInstruction.ConstantPlm:
                case SplatInstruction.GlobalPlm:
                case SplatInstruction.ArrayPlm:
                case SplatInstruction.RoutinePlm:
                case SplatInstruction.DefaultPlm:
                case SplatInstruction.StubPlm:
                    // Symbol definition
                    if (compileThis)
                    {
                        var ident = ExtractSecondToken(S);
                        f.LogIf(da, "I6 defines %S here\n", ident);
                        Dictionaries.Create(state.I6LevelSymbols, ident);
                    }
                    break;
                case SplatInstruction.IfdefPlm:
                case SplatInstruction.IfndefPlm:
                    {
                        var ident = ExtractRestOfText(S);
                        ThrowErrorForConfigurationIdentifier(errors, ident);
                        // Decide whether symbol defined
                        var result = false;
                        var symbol = LargeScale.ArchitecturalSymbol(I, ident);
                        if (symbol is not null)
                            result = !InterSymbol.DefinedElsewhere(symbol);
                        else if (Dictionaries.Find(state.I6LevelSymbols, ident) is not null)
                            result = true;
                        f.LogIf(da, "Must decide if %S defined: %s\n", ident, result ? "yes" : "no");
                        if (f.DebuggingLog.AspectSwitchedOn(da)) Streams.Indent(f.DebugLog);
                        if (SplatInstruction.Plm(P) == SplatInstruction.IfndefPlm) result = !result;
                        StackUp(errors, state, result);
                        compileThis = false;
                        break;
                    }
                case SplatInstruction.IftruePlm:
                    {
                        var ident = ExtractRestOfText(S);
                        int result = -1; // NOT_APPLICABLE
                        var cond = ident;
                        var mr2 = new MatchResults();
                        foreach (var (pattern, test) in Comparisons)
                        {
                            if (Regexp.Match(mr2, cond, pattern))
                            {
                                var identifier = mr2.Exp[0];
                                ThrowErrorForConfigurationIdentifier(errors, identifier);
                                var symbol = LargeScale.ArchitecturalSymbol(I, identifier);
                                if (symbol is not null)
                                {
                                    var V = InterSymbol.EvaluateToInt(symbol);
                                    var W = Str.Atoi(mr2.Exp[1], 0);
                                    result = V >= 0 && test(V, W) ? 1 : 0;
                                }
                            }
                        }
                        if (result == -1)
                        {
                            errors.Issue(
                                "conditional compilation is too difficult: #iftrue on '%S' " +
                                "(can only test SYMBOL == DECIMALVALUE, or >, <, >=, <=, where " +
                                "the DECIMALVALUE is non-negative, and even then only for a few " +
                                "symbols, of which 'WORDSIZE' is the most useful)", cond);
                            result = 0;
                        }
                        f.LogIf(da, "Must decide if %S: ", cond);
                        f.LogIf(da, "%s\n", result != 0 ? "true" : "false");
                        if (f.DebuggingLog.AspectSwitchedOn(da)) Streams.Indent(f.DebugLog);
                        StackUp(errors, state, result != 0);
                        compileThis = false;
                        break;
                    }
                case SplatInstruction.IfnotPlm:
                    f.LogIf(da, "ifnot\n");
                    if (state.CcSp == 0)
                        errors.Issue("conditional compilation wrongly structured: #ifnot at top level", null);
                    else
                        state.CcStack[state.CcSp - 1] = !state.CcStack[state.CcSp - 1];
                    compileThis = false;
                    break;
                case SplatInstruction.EndifPlm:
                    if (f.DebuggingLog.AspectSwitchedOn(da)) Streams.Outdent(f.DebugLog);
                    f.LogIf(da, "endif\n");
                    state.CcSp--;
                    if (state.CcSp < 0)
                    {
                        state.CcSp = 0;
                        errors.Issue("conditional compilation wrongly structured: too many #endif", null);
                    }
                    compileThis = false;
                    break;
            }
        }
        if (!compileThis) NodePlacement.Remove(P);
    }

    private static readonly (string Pattern, Func<int, int, bool> Test)[] Comparisons =
    [
        (" *(%C+?) *== *(%d+) *", (V, W) => V == W),
        (" *(%C+?) *>= *(%d+) *", (V, W) => V >= W),
        (" *(%C+?) *> *(%d+) *", (V, W) => V > W),
        (" *(%C+?) *<= *(%d+) *", (V, W) => V <= W),
        (" *(%C+?) *< *(%d+) *", (V, W) => V < W),
    ];

    private static readonly TextStream CfgfSuffix = Str.Literal("_CFGF");
    private static readonly TextStream CfgvSuffix = Str.Literal("_CFGV");

    private static void ThrowErrorForConfigurationIdentifier(I6Errors errors, TextStream? identifier)
    {
        for (var i = 0; i < Str.Len(identifier); i++)
            if (Str.GetAt(identifier, i) == '`')
            {
                if (Str.SuffixEq(identifier, CfgfSuffix, 5) || Str.SuffixEq(identifier, CfgvSuffix, 5))
                    errors.Issue(
                        "#iftrue, #iffalse, #ifdef and #ifndef should not be used with kit " +
                        "configuration values such as '%S', since those values are not known " +
                        "when the kit is being compiled: use regular 'if (S)' or 'if (S == V)'",
                        identifier);
                break;
            }
    }

    private static void StackUp(I6Errors errors, RccState state, bool result)
    {
        if (state.CcSp >= MaxCcStackSize)
        {
            state.CcSp = MaxCcStackSize;
            errors.Issue("conditional compilation wrongly structured: too many nested #ifdef or #iftrue", null);
        }
        else
        {
            state.CcStack[state.CcSp++] = result;
        }
    }

    /// <summary>The second token of a directive: <c>FROG</c> in <c>#Iftrue FROG == 2</c>.</summary>
    private static TextStream ExtractSecondToken(TextStream? S)
    {
        var ident = Str.New();
        var tcount = 0;
        for (var i = 0; i < Str.Len(S); i++)
        {
            var c = Str.GetAt(S, i);
            if (c == ' ' || c == '\t' || c == '\n')
            {
                if (tcount == 1) tcount = 2;
                else if (tcount == 2) break;
            }
            else
            {
                if (tcount == 0) tcount = 1;
                if (c == ';' || c == '-') break;
                if (tcount == 2) Streams.PutC(c, ident);
            }
        }
        return ident;
    }

    /// <summary>The text after the first token of a directive: <c>FROG == 2</c> in <c>#Iftrue FROG == 2</c>.</summary>
    private static TextStream ExtractRestOfText(TextStream? S)
    {
        var ident = Str.New();
        var tcount = 0;
        for (var i = 0; i < Str.Len(S); i++)
        {
            var c = Str.GetAt(S, i);
            if (c == ' ' || c == '\t' || c == '\n')
            {
                if (tcount == 1) tcount = 2;
            }
            else
            {
                if (tcount == 0) tcount = 1;
                if (c == ';' || c == '-') break;
                if (tcount == 2) Streams.PutC(c, ident);
            }
        }
        return ident;
    }
}
