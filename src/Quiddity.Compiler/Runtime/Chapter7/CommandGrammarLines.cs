// Ported from Inform 7, runtime module: Chapter 7/Command Grammar Lines.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Compiler.Runtime.RuntimeModule;
using KH = Quiddity.Pipeline.KitHierarchy;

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
    public static CgLineCompilationData? NewCompilationData(CompilerModule cm, CgLine? cg)
    {
        var cglcd = new CgLineCompilationData
        {
            MetadataPackage = null,
            XrefIname = null,
            SuppressCompilation = 0,
            CondTokenIname = null,
            CondTokenCompiled = 0,
            MistakeIname = null,
            BelongsToCg = null,
            NextWithAction = null,
        };
        return cglcd;
    }

    public static int ListTakeOutOneWordGrammar(CompilerModule cm, CommandGrammar? cg)
    {
        var entriesMade = 0;
        if (cg!.CgIs != IFModule.CgIsSubject)
            InternalErrorException.Raise("One-word optimisation applies only to CG_IS_SUBJECT", "inform7/runtime-module/Chapter 7/Command Grammar Lines.w", 48);
        foreach (var cgl in CommandGrammars.UnsortedLines(cg))
        {
            var wn = CGLines.CglContainsSingleUnconditionalWord(cm, cgl);
            if (wn >= 0)
            {
                var content = Str.New();
                cm.Foundation.WriteTo(content, "%w", cm.Words.Lexer.WordText(wn));
                EmitArrays.DwordEntry(cm, content); entriesMade++;
                cgl.CompilationData.SuppressCompilation = 1;
            }
        }
        return entriesMade;
    }

    public static InterName? GetCondTokenIname(CompilerModule cm, CgLine? cgl)
    {
        if (cgl!.CompilationData.CondTokenIname is null)
            cgl.CompilationData.CondTokenIname =
                Hierarchy.MakeInameIn(cm, ConditionalTokenFnHl,
                    Hierarchy.CompletionPackage(cm, CondTokensHap));
        return cgl.CompilationData.CondTokenIname;
    }

    public static InterName? GetMistakeIname(CompilerModule cm, CgLine? cgl)
    {
        if (cgl!.CompilationData.MistakeIname is null)
            cgl.CompilationData.MistakeIname =
                Hierarchy.MakeInameIn(cm, MistakeFnHl,
                    Hierarchy.CompletionPackage(cm, MistakesHap));
        return cgl.CompilationData.MistakeIname;
    }

    public static void ListAssertOwnership(CompilerModule cm, CommandGrammar? cg)
    {
        foreach (var cgl in CommandGrammars.UnsortedLines(cg!))
            cgl.CompilationData.BelongsToCg = cg;
    }

    public static void ListWithActionAdd(CompilerModule cm, CgLine? listHead, CgLine? cgl)
    {
        if (listHead is null) InternalErrorException.Raise("tried to add to null action list", "inform7/runtime-module/Chapter 7/Command Grammar Lines.w", 104);
        while (listHead!.CompilationData.NextWithAction is not null)
            listHead = listHead.CompilationData.NextWithAction;
        listHead.CompilationData.NextWithAction = cgl;
    }

    public static void CompileCgLine(CompilerModule cm, GprKit? kit, CgLine? cgl, int cgIs, int genuinelyVerbal)
    {
        var KV = cm.Kinds.KValue;
        cm.Foundation.LogIf(IFModule.GrammarDa, "Compiling grammar line: $g\n", cgl);

        cm.Syntax.CurrentSentence = cgl!.WhereGrammarSpecified;
        GPRs.BeginLine(cm, kit);

        if (cgIs == IFModule.CgIsCommand)
            EmitArrays.InameEntry(cm, Hierarchy.Find(cm, VerbDirectiveDividerHl));
        if (cgIs == IFModule.CgIsValue)
        {
            if (kit!.GVISVALUEInstanceMode != 0)
            {
                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.EqBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KV, kit.InstanceS);
                CompileValues.ToCodeVal(cm, cgl.CglType.Term[0].What);
                EmitCode.Up(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
            }
        }
        if (CGLines.Conditional(cm, cgl) != 0)
            CglCompileExtraTokenForCondition(cm, kit, cgl, cgIs);
        if (cgl.Mistaken != 0)
            CglCompileExtraTokenForMistake(cm, cgl, cgIs);

        CgToken? tokenFrom, tokenTo;
        {
            var token = cgl.Tokens;
            if (genuinelyVerbal != 0 && token is not null) token = token.NextToken;
            tokenFrom = token; tokenTo = token;
            for (; token is not null; token = token.NextToken) tokenTo = token;
        }

        if (cm.Foundation.Errors.ProblemCount == 0)
            CompileTokenRange(cm, kit, tokenFrom, tokenTo, cgIs, null);

        if (cgIs == IFModule.CgIsCommand)
        {
            if (CglCompileResultOfMistake(cm, kit, cgl) == 0)
            {
                EmitArrays.InameEntry(cm, Hierarchy.Find(cm, VerbDirectiveResultHl));
                EmitArrays.InameEntry(cm, RTActions.DoubleSharp(cm, cgl.ResultingAction));
                if (cgl.Reversed != 0)
                {
                    EmitArrays.InameEntry(cm, Hierarchy.Find(cm, VerbDirectiveReverseHl));
                }
            }
        }
        if (cgIs == IFModule.CgIsPropertyName || cgIs == IFModule.CgIsToken)
        {
            EmitCode.Inv(cm, Primitives.ReturnBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, kit!.RvS);
            EmitCode.Up(cm);
            EmitCode.PlaceLabel(cm, kit.FailLabel);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KV, kit.RvS);
            EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.GprPrepositionHl));
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefIname(cm, KV, Hierarchy.Find(cm, KH.WnHl));
            EmitCode.ValSymbol(cm, KV, kit.OriginalWnS);
            EmitCode.Up(cm);
        }
        if (cgIs == IFModule.CgIsConsult)
        {
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.OrBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.EqBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, kit!.RangeWordsS);
            EmitCode.ValNumber(cm, 0);
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.EqBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.MinusBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.WnHl));
            EmitCode.ValSymbol(cm, KV, kit.RangeFromS);
            EmitCode.Up(cm);
            EmitCode.ValSymbol(cm, KV, kit.RangeWordsS);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.ReturnBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, kit.RvS);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);

            EmitCode.PlaceLabel(cm, kit.FailLabel);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KV, kit.RvS);
            EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.GprPrepositionHl));
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefIname(cm, KV, Hierarchy.Find(cm, KH.WnHl));
            EmitCode.ValSymbol(cm, KV, kit.OriginalWnS);
            EmitCode.Up(cm);
        }
        if (cgIs == IFModule.CgIsSubject)
        {
            ParseName.CompileResetCodeAfterFailedLine(cm, kit, cgl.Pluralised);
        }
        if (cgIs == IFModule.CgIsValue)
        {
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefIname(cm, KV, Hierarchy.Find(cm, KH.ParsedNumberHl));
            CompileValues.ToCodeVal(cm, cgl.CglType.Term[0].What);
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.ReturnBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, cm.Kinds.KObject, Hierarchy.Find(cm, KH.GprNumberHl));
            EmitCode.Up(cm);
            EmitCode.PlaceLabel(cm, kit!.FailLabel);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefIname(cm, KV, Hierarchy.Find(cm, KH.WnHl));
            EmitCode.ValSymbol(cm, KV, kit.OriginalWnS);
            EmitCode.Up(cm);

            if (kit.GVISVALUEInstanceMode != 0)
            {
                EmitCode.Up(cm); EmitCode.Up(cm);
            }
        }
    }

    public static void CglCompileExtraTokenForMistake(CompilerModule cm, CgLine? cgl, int cgIs)
    {
        EmitArrays.InameEntry(cm, GetMistakeIname(cm, cgl));
        var desc = Str.New();
        cm.Foundation.WriteTo(desc, "mistake token %d", 100 + cgl!.AllocationId);
        Sequence.Queue(cm, MistakeAgent, cgl, desc);
    }

    public static void MistakeAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var cgl = (CgLine)t!.Data!;
        var KV = cm.Kinds.KValue;
        var save = ImperativeFunctions.Begin(cm, GetMistakeIname(cm, cgl));

        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.NeBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KObject, Hierarchy.Find(cm, KH.ActorHl));
        EmitCode.ValIname(cm, cm.Kinds.KObject, Hierarchy.Find(cm, KH.PlayerHl));
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.GprFailHl));
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, KH.UnderstandAsMistakeNumberHl));
        EmitCode.ValNumber(cm, (uint)(100 + cgl.AllocationId));
        EmitCode.Up(cm);

        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.GprPrepositionHl));
        EmitCode.Up(cm);

        ImperativeFunctions.End(cm, save);
    }

    public static int CglCompileResultOfMistake(CompilerModule cm, GprKit? kit, CgLine? cgl)
    {
        if (cgl!.Mistaken != 0)
        {
            EmitArrays.InameEntry(cm, Hierarchy.Find(cm, VerbDirectiveResultHl));
            EmitArrays.InameEntry(cm, Hierarchy.Find(cm, MistakeactionHl));
            return 1;
        }
        return 0;
    }

    public static void MistakeActionSub(CompilerModule cm)
    {
        var KV = cm.Kinds.KValue;
        var iname = Hierarchy.Find(cm, MistakeactionsubHl);
        var save = ImperativeFunctions.Begin(cm, iname);

        EmitCode.Inv(cm, Primitives.SwitchBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.UnderstandAsMistakeNumberHl));
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        foreach (var cgl in cm.Foundation.Memory.LoopOver<CgLine>())
            if (cgl.Mistaken != 0)
            {
                cm.Syntax.CurrentSentence = cgl.WhereGrammarSpecified;
                ParseNode? spec;
                if (Wordings.Empty(cgl.MistakeResponseText))
                    spec = Specifications.NewUNKNOWN(cm, cgl.MistakeResponseText);
                else if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SValue,
                    cgl.MistakeResponseText) != 0)
                    spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                else spec = Specifications.NewUNKNOWN(cm, cgl.MistakeResponseText);
                EmitCode.Inv(cm, Primitives.CaseBip);
                EmitCode.Down(cm);
                EmitCode.ValNumber(cm, (uint)(100 + cgl.AllocationId));
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                EmitCode.Call(cm, Hierarchy.Find(cm, KH.ParsererrorHl));
                EmitCode.Down(cm);
                CompileValues.ToCodeValOfKind(cm, spec, cm.Kinds.KText);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }

        EmitCode.Inv(cm, Primitives.DefaultBip);
        EmitCode.Down(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.PrintBip);
        EmitCode.Down(cm);
        EmitCode.ValText(cm, Str.Literal("I didn't understand that sentence.\n"));
        EmitCode.Up(cm);
        EmitCode.Rtrue(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, KH.Say_PHl));
        EmitCode.ValNumber(cm, 1);
        EmitCode.Up(cm);

        ImperativeFunctions.End(cm, save);

        var maIname = Hierarchy.Find(cm, MistakeactionHl);
        Emit.UncheckedNumericConstant(cm, maIname, 10000);
        Hierarchy.MakeAvailable(cm, maIname);
    }

    public static void CglCompileExtraTokenForCondition(CompilerModule cm, GprKit? kit, CgLine? cgl, int cgIs)
    {
        if (cgIs == IFModule.CgIsCommand)
        {
            EmitArrays.InameEntry(cm, GetCondTokenIname(cm, cgl));
        }
        else
        {
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.EqBip);
            EmitCode.Down(cm);
            EmitCode.Call(cm, GetCondTokenIname(cm, cgl));
            EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, KH.GprFailHl));
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.JumpBip);
            EmitCode.Down(cm);
            EmitCode.Lab(cm, kit!.FailLabel);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        if (cgl!.CompilationData.CondTokenCompiled == 0)
        {
            cgl.CompilationData.CondTokenCompiled = 1;
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "conditional token %W", Node.GetText(CGLines.GetUnderstandCond(cm, cgl)));
            Sequence.Queue(cm, CondAgent, cgl, desc);
        }
    }

    public static void CondAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var cgl = (CgLine)t!.Data!;
        var KV = cm.Kinds.KValue;
        cm.Syntax.CurrentSentence = cgl.WhereGrammarSpecified;

        var save = ImperativeFunctions.Begin(cm, GetCondTokenIname(cm, cgl));

        var spec = CGLines.GetUnderstandCond(cm, cgl);
        var prop = cgl.UnderstandWhenProp;

        if (spec is not null || prop is not null)
        {
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            if (spec is not null && prop is not null)
            {
                EmitCode.Inv(cm, Primitives.AndBip);
                EmitCode.Down(cm);
            }
            if (spec is not null) CompileValues.ToCodeValOfKind(cm, spec, cm.Kinds.KTruthState);
            if (prop is not null) CompilePropositions.ToTestAsCondition(cm, Rvalues.NewSelfObjectConstant(cm), prop);
            if (spec is not null && prop is not null)
            {
                EmitCode.Up(cm);
            }
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.ReturnBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.GprPrepositionHl));
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.GprFailHl));
        EmitCode.Up(cm);

        ImperativeFunctions.End(cm, save);
    }

    public static InterName? Slash(CompilerModule cm, CgToken? fromToken, CgToken? toToken)
    {
        var sgpr = cm.Foundation.Memory.Create<SlashGpr>();
        sgpr.FirstChoice = fromToken;
        sgpr.LastChoice = toToken;
        var PR = Hierarchy.LocalPackage(cm, SlashTokensHap);
        sgpr.SgprIname = Hierarchy.MakeInameIn(cm, SlashFnHl, PR);
        var desc = Str.New();
        cm.Foundation.WriteTo(desc, "slash GPR %d", sgpr.AllocationId);
        Sequence.Queue(cm, SlashGPRAgent, sgpr, desc);
        return sgpr.SgprIname;
    }

    public static void SlashGPRAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var sgpr = (SlashGpr)t!.Data!;
        var save = ImperativeFunctions.Begin(cm, sgpr.SgprIname);
        var kit = GPRs.NewKit(cm);
        GPRs.AddOriginalVar(cm, kit);
        GPRs.AddStandardVars(cm, kit);
        CompileTokenRange(cm, kit,
            sgpr.FirstChoice, sgpr.LastChoice, IFModule.CgIsToken, kit.GroupWnS);
        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, KH.GprPrepositionHl));
        EmitCode.Up(cm);
        ImperativeFunctions.End(cm, save);
    }

    public static void CompileTokenRange(CompilerModule cm, GprKit? kit, CgToken? tokenFrom, CgToken? tokenTo, int cgIs, InterSymbol? groupWnS)
    {
        var f = cm.Foundation;
        var KV = cm.Kinds.KValue;
        var codeMode = true; if (cgIs == IFModule.CgIsCommand) codeMode = false;
        var slashEquivalenceClass = 0;
        var alternativeNumber = 0;
        var emptyTextAllowedInClass = false;
        InterSymbol? nextReservedLabel = null;
        InterSymbol? eogReservedLabel = null;
        f.LogIf(IFModule.GrammarConstructionDa, "Compiling token range $c -> $c\n", tokenFrom, tokenTo);
        Streams.Indent(f.DebugLog);
        for (var token = tokenFrom;
            token is not null && token != tokenTo!.NextToken;
            token = token.NextToken)
        {
            f.LogIf(IFModule.GrammarConstructionDa, "Compiling token $c\n", token);
            bool firstTokenInClass = true, lastTokenInClass = true;

            if (token.SlashClass != 0)
            {
                // Begin a slashed alternative
                firstTokenInClass = false;
                lastTokenInClass = false;
                if (token.NextToken is null ||
                    token.NextToken.SlashClass != token.SlashClass)
                    lastTokenInClass = true;
                if (token.SlashClass != slashEquivalenceClass)
                {
                    firstTokenInClass = true;
                    emptyTextAllowedInClass = token.SlashDashDash != 0;
                }
                slashEquivalenceClass = token.SlashClass;
            }
            else
            {
                slashEquivalenceClass = 0;
                emptyTextAllowedInClass = false;
            }
            if (firstTokenInClass) alternativeNumber = 1;
            else alternativeNumber++;

            InterSymbol? jumpOnFail = null;
            if (kit is not null) jumpOnFail = kit.FailLabel;

            if (slashEquivalenceClass > 0)
            {
                // Compile code before a slashed alternative
                if (codeMode)
                {
                    if (firstTokenInClass)
                    {
                        EmitCode.Inv(cm, Primitives.StoreBip);
                        EmitCode.Down(cm);
                        EmitCode.RefSymbol(cm, KV, kit!.GroupWnS);
                        EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.WnHl));
                        EmitCode.Up(cm);
                    }
                    if (nextReservedLabel is not null) EmitCode.PlaceLabel(cm, nextReservedLabel);
                    var L = Str.New();
                    f.WriteTo(L, ".class_%d_%d_%d", kit!.CurrentGrammarBlock,
                        slashEquivalenceClass, alternativeNumber + 1);
                    nextReservedLabel = EmitCode.ReserveLabel(cm, L);

                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefIname(cm, KV, Hierarchy.Find(cm, KH.WnHl));
                    EmitCode.ValSymbol(cm, KV, kit.GroupWnS);
                    EmitCode.Up(cm);

                    if (!lastTokenInClass || emptyTextAllowedInClass)
                    {
                        jumpOnFail = nextReservedLabel;
                    }
                }
            }

            if (emptyTextAllowedInClass && !codeMode)
            {
                // Compile a slash GPR for the alternatives
                var firstChoice = token;
                while (token.NextToken is not null &&
                        token.NextToken.SlashClass == token.SlashClass)
                    token = token.NextToken;
                var lastChoice = token;
                var iname = Slash(cm, firstChoice, lastChoice);
                EmitArrays.InameEntry(cm, iname);
                lastTokenInClass = true;
            }
            else
            {
                var consultMode = cgIs == IFModule.CgIsConsult ? 1 : 0;
                if (f.Errors.ProblemCount == 0)
                    RTCommandGrammarTokens.Compile(cm, kit, token, codeMode ? 1 : 0,
                        jumpOnFail, consultMode);
            }

            if (slashEquivalenceClass > 0)
            {
                // Compile code after a slashed alternative
                if (codeMode)
                {
                    if (lastTokenInClass)
                    {
                        if (emptyTextAllowedInClass)
                        {
                            JumpToEndOfGroup(cm, kit!, slashEquivalenceClass, ref eogReservedLabel);
                            if (nextReservedLabel is not null)
                                EmitCode.PlaceLabel(cm, nextReservedLabel);
                            nextReservedLabel = null;
                            EmitCode.Inv(cm, Primitives.StoreBip);
                            EmitCode.Down(cm);
                            EmitCode.RefIname(cm, KV, Hierarchy.Find(cm, KH.WnHl));
                            EmitCode.ValSymbol(cm, KV, kit!.GroupWnS);
                            EmitCode.Up(cm);
                        }
                        if (eogReservedLabel is not null) EmitCode.PlaceLabel(cm, eogReservedLabel);
                        eogReservedLabel = null;
                    }
                    else
                    {
                        JumpToEndOfGroup(cm, kit!, slashEquivalenceClass, ref eogReservedLabel);
                    }
                }
                else
                {
                    if (!lastTokenInClass)
                        EmitArrays.InameEntry(cm, Hierarchy.Find(cm, VerbDirectiveSlashHl));
                }
            }
        }
        Streams.Outdent(f.DebugLog);
    }

    // Upstream's paragraph "Jump to end of group".
    private static void JumpToEndOfGroup(CompilerModule cm, GprKit kit, int slashEquivalenceClass,
        ref InterSymbol? eogReservedLabel)
    {
        if (eogReservedLabel is null)
        {
            var L = Str.New();
            cm.Foundation.WriteTo(L, ".class_%d_%d_end",
                kit.CurrentGrammarBlock, slashEquivalenceClass);
            eogReservedLabel = EmitCode.ReserveLabel(cm, L);
        }
        EmitCode.Inv(cm, Primitives.JumpBip);
        EmitCode.Down(cm);
        EmitCode.Lab(cm, eogReservedLabel);
        EmitCode.Up(cm);
    }
}
