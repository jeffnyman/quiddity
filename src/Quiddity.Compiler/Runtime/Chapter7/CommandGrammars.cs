// Ported from Inform 7, runtime module: Chapter 7/Command Grammars.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Compiler.Runtime.RuntimeModule;
using KH = Quiddity.Pipeline.KitHierarchy;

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
    // Upstream's PARSING_DATA_FOR_SUBJ.
    private static ParsingData? Data(CompilerModule cm, InferenceSubject? subj) =>
        (ParsingData?)subj!.AdditionalDataForFeatures[cm.If.ParsingFeature!.AllocationId];

    public static void CompileGenericConstants(CompilerModule cm)
    {
        var VM = Task.Vm(cm);
        if (TargetVMs.Is16Bit(VM))
        {
            GrammarConstant(cm, ReparseCodeHl, 10000);
        }
        else
        {
            GrammarConstant(cm, ReparseCodeHl, 0x40000000);
        }
        GrammarConstant(cm, VerbDirectiveMetaHl, 1);
        GrammarConstant(cm, VerbDirectiveNounFilterHl, 1);
        GrammarConstant(cm, VerbDirectiveScopeFilterHl, 1);
        GrammarConstant(cm, VerbDirectiveReverseHl, 1);
        GrammarConstant(cm, VerbDirectiveSlashHl, 1);
        GrammarConstant(cm, VerbDirectiveDividerHl, 1);
        GrammarConstant(cm, VerbDirectiveResultHl, 2);
        GrammarConstant(cm, VerbDirectiveSpecialHl, 3);
        GrammarConstant(cm, VerbDirectiveNumberHl, 4);
        GrammarConstant(cm, VerbDirectiveNounHl, 5);
        GrammarConstant(cm, VerbDirectiveMultiHl, 6);
        GrammarConstant(cm, VerbDirectiveMultiinsideHl, 7);
        GrammarConstant(cm, VerbDirectiveMultiheldHl, 8);
        GrammarConstant(cm, VerbDirectiveHeldHl, 9);
        GrammarConstant(cm, VerbDirectiveCreatureHl, 10);
        GrammarConstant(cm, VerbDirectiveTopicHl, 11);
        GrammarConstant(cm, VerbDirectiveMultiexceptHl, 12);
    }

    public static void CompileNonGenericConstants(CompilerModule cm)
    {
        GrammarConstant(cm, DictWordSizeHl,
            cm.Core.GlobalCompilationSettings.DictionaryResolution);
        if (TargetVMs.Is16Bit(Task.Vm(cm)))
            GrammarConstant(cm, DictEntryBytesHl, 8);
    }

    public static InterName? InameForI6ParserToken(CompilerModule cm, CgToken? cgt)
    {
        switch (cgt!.GrammarTokenCode)
        {
            case IFModule.NounTokenGtc: return Hierarchy.Find(cm, VerbDirectiveNounHl);
            case IFModule.MultiTokenGtc: return Hierarchy.Find(cm, VerbDirectiveMultiHl);
            case IFModule.MultiinsideTokenGtc: return Hierarchy.Find(cm, VerbDirectiveMultiinsideHl);
            case IFModule.MultiheldTokenGtc: return Hierarchy.Find(cm, VerbDirectiveMultiheldHl);
            case IFModule.HeldTokenGtc: return Hierarchy.Find(cm, VerbDirectiveHeldHl);
            case IFModule.CreatureTokenGtc: return Hierarchy.Find(cm, VerbDirectiveCreatureHl);
            case IFModule.TopicTokenGtc: return Hierarchy.Find(cm, VerbDirectiveTopicHl);
            case IFModule.MultiexceptTokenGtc: return Hierarchy.Find(cm, VerbDirectiveMultiexceptHl);
            default: InternalErrorException.Raise("tried to find inter name for invalid GTC", "inform7/runtime-module/Chapter 7/Command Grammars.w", 60); break;
        }
        return null;
    }

    public static InterName? GrammarConstant(CompilerModule cm, int N, int V)
    {
        var iname = Hierarchy.Find(cm, N);
        Emit.NumericConstant(cm, iname, (uint)V);
        Hierarchy.MakeAvailable(cm, iname);
        return iname;
    }

    public static CgCompilationData? NewCompilationData(CompilerModule cm, CommandGrammar? cg)
    {
        var cgcd = new CgCompilationData
        {
            CgPackage = null,
            ConsultFnIname = null,
            PropertyGPRFnIname = null,
            CgTokenIname = null,
            CGISTOKENIdentifier = Str.New(),
        };
        return cgcd;
    }

    public static PackageRequest? Package(CompilerModule cm, CommandGrammar? cg)
    {
        if (cg!.CompilationData.CgPackage is null)
            cg.CompilationData.CgPackage =
                Hierarchy.CompletionPackage(cm, CommandGrammarsHap);
        return cg.CompilationData.CgPackage;
    }

    public static InterName? GetPropertyGPRFnIname(CompilerModule cm, CommandGrammar? cg)
    {
        if (cg is null || cg.CgIs != IFModule.CgIsPropertyName)
            InternalErrorException.Raise("prn_iname unavailable", "inform7/runtime-module/Chapter 7/Command Grammars.w", 114);
        if (cg!.CompilationData.PropertyGPRFnIname is null)
            cg.CompilationData.PropertyGPRFnIname =
                Hierarchy.MakeInameIn(cm, PropertyGprFnHl, Package(cm, cg));
        return cg.CompilationData.PropertyGPRFnIname;
    }

    public static InterName? GetCgTokenIname(CompilerModule cm, CommandGrammar? cg)
    {
        if (cg is null || cg.CgIs != IFModule.CgIsToken)
            InternalErrorException.Raise("cg_token_iname unavailable", "inform7/runtime-module/Chapter 7/Command Grammars.w", 128);
        if (cg!.CompilationData.CgTokenIname is null)
        {
            if (Str.Len(cg.CompilationData.CGISTOKENIdentifier) > 0)
                cg.CompilationData.CgTokenIname =
                    HierarchyLocations.FindByName(Emit.Tree(cm),
                        cg.CompilationData.CGISTOKENIdentifier);
            else
                cg.CompilationData.CgTokenIname =
                    Hierarchy.MakeInameIn(cm, ParseLineFnHl, Package(cm, cg));
        }
        return cg.CompilationData.CgTokenIname;
    }

    public static void SetCGISTOKENIdentifier(CompilerModule cm, CommandGrammar? cg, Wording W)
    {
        if (cg!.CompilationData.CgTokenIname is not null) InternalErrorException.Raise("too late to translate", "inform7/runtime-module/Chapter 7/Command Grammars.w", 143);
        cm.Foundation.WriteTo(cg.CompilationData.CGISTOKENIdentifier, "%N", Wordings.FirstWn(W));
    }

    public static InterName? GetConsultFnIname(CompilerModule cm, CommandGrammar? cg)
    {
        if (cg is null || cg.CgIs != IFModule.CgIsConsult)
            InternalErrorException.Raise("cg_token_iname unavailable", "inform7/runtime-module/Chapter 7/Command Grammars.w", 152);
        if (cg!.CompilationData.ConsultFnIname is null)
            cg.CompilationData.ConsultFnIname =
                Hierarchy.MakeInameIn(cm, ConsultFnHl, Package(cm, cg));
        return cg.CompilationData.ConsultFnIname;
    }

    public static void CompileAll(CompilerModule cm)
    {
        var f = cm.Foundation;
        foreach (var cg in f.Memory.LoopOver<CommandGrammar>())
            if (cg.CgIs == IFModule.CgIsToken)
            {
                var desc = Str.New();
                f.WriteTo(desc, "command grammar for token");
                Sequence.QueueAt(cm, TokenAgent, cg, desc, cg.WhereCgCreated);
            }

        foreach (var cg in f.Memory.LoopOver<CommandGrammar>())
            if (cg.CgIs == IFModule.CgIsCommand)
            {
                var desc = Str.New();
                f.WriteTo(desc, "command grammar for command '%W'", cg.Command);
                Sequence.QueueAt(cm, CommandAgent, cg, desc, cg.WhereCgCreated);
            }

        foreach (var cg in f.Memory.LoopOver<CommandGrammar>())
            if (cg.CgIs == IFModule.CgIsConsult)
            {
                var desc = Str.New();
                f.WriteTo(desc, "command grammar for consult at '%W'",
                    Node.GetText(cg.WhereCgCreated));
                Sequence.QueueAt(cm, ConsultAgent, cg, desc, cg.WhereCgCreated);
            }

        foreach (var cg in f.Memory.LoopOver<CommandGrammar>())
            if (cg.CgIs == IFModule.CgIsPropertyName)
            {
                var desc = Str.New();
                f.WriteTo(desc, "command grammar for property '%W'",
                    cg.PrnUnderstood!.Name);
                Sequence.QueueAt(cm, PropertyAgent, cg, desc, cg.WhereCgCreated);
            }
    }

    // The opening of a GPR function: wn is saved and the result is GPR_PREPOSITION.
    private static void StoreWnAndPreposition(CompilerModule cm, GprKit kit)
    {
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, cm.Kinds.KValue, kit.OriginalWnS);
        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, KH.WnHl));
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, cm.Kinds.KValue, kit.RvS);
        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, KH.GprPrepositionHl));
        EmitCode.Up(cm);
    }

    private static void ReturnGprFail(CompilerModule cm)
    {
        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, KH.GprFailHl));
        EmitCode.Up(cm);
    }

    public static void TokenAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var cg = (CommandGrammar)t!.Data!;
        if (CGLines.ListLength(cm, cg) == 0) return;
        cm.Foundation.LogIf(IFModule.GrammarDa, "Compiling command grammar $G\n", cg);

        var kit = GPRs.NewKit(cm);
        var iname = GetCgTokenIname(cm, cg);
        var save = ImperativeFunctions.Begin(cm, iname);
        GPRs.AddOriginalVar(cm, kit);
        GPRs.AddStandardVars(cm, kit);
        StoreWnAndPreposition(cm, kit);
        CompileGeneral(cm, kit, cg);
        ReturnGprFail(cm);
        ImperativeFunctions.End(cm, save);
    }

    public static void CommandAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var cg = (CommandGrammar)t!.Data!;
        if (CGLines.ListLength(cm, cg) == 0) return;
        cm.Foundation.LogIf(IFModule.GrammarDa, "Compiling command grammar $G\n", cg);

        var PR = Hierarchy.CompletionPackage(cm, CommandsHap);
        var arrayIname = Hierarchy.MakeInameIn(cm, VerbDeclarationArrayHl, PR);
        var save = EmitArrays.BeginVerb(cm, arrayIname, cm.Kinds.KValue);
        if (Wordings.Empty(cg.Command))
        {
            EmitArrays.DwordEntry(cm, Str.Literal("no.verb"));
        }
        else
        {
            var WD = Str.New();
            cm.Foundation.WriteTo(WD, "%N", Wordings.FirstWn(cg.Command));
            EmitArrays.DwordEntry(cm, WD);
            for (var i = 0; i < cg.NoAliasedCommands; i++)
            {
                var AD = Str.New();
                cm.Foundation.WriteTo(AD, "%N", Wordings.FirstWn(cg.AliasedCommand[i]));
                EmitArrays.DwordEntry(cm, AD);
            }
        }
        CompileGeneral(cm, null, cg);
        EmitArrays.End(cm, save);

        if (Wordings.Empty(cg.Command))
        {
            Emit.NumericConstant(cm, Hierarchy.MakeInameIn(cm, NoVerbVerbDefinedHl, PR), 1);
        }
    }

    public static void ConsultAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var cg = (CommandGrammar)t!.Data!;
        if (CGLines.ListLength(cm, cg) == 0) return;
        cm.Foundation.LogIf(IFModule.GrammarDa, "Compiling command grammar $G\n", cg);

        var kit = GPRs.NewKit(cm);
        var iname = GetConsultFnIname(cm, cg);
        var save = ImperativeFunctions.Begin(cm, iname);
        GPRs.AddRangeVars(cm, kit);
        GPRs.AddOriginalVar(cm, kit);
        GPRs.AddStandardVars(cm, kit);
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, KH.WnHl));
        EmitCode.ValSymbol(cm, cm.Kinds.KValue, kit.RangeFromS);
        EmitCode.Up(cm);
        StoreWnAndPreposition(cm, kit);
        CompileGeneral(cm, kit, cg);
        ReturnGprFail(cm);
        ImperativeFunctions.End(cm, save);
    }

    public static void PropertyAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var cg = (CommandGrammar)t!.Data!;
        if (CGLines.ListLength(cm, cg) == 0) return;
        cm.Foundation.LogIf(IFModule.GrammarDa, "Compiling command grammar $G\n", cg);

        var kit = GPRs.NewKit(cm);
        var iname = GetPropertyGPRFnIname(cm, cg);
        var save = ImperativeFunctions.Begin(cm, iname);
        GPRs.AddOriginalVar(cm, kit);
        GPRs.AddStandardVars(cm, kit);
        StoreWnAndPreposition(cm, kit);
        CompileGeneral(cm, kit, cg);
        ReturnGprFail(cm);
        ImperativeFunctions.End(cm, save);
    }

    public static void CompileForValueGPR(CompilerModule cm, GprKit? kit, CommandGrammar? cg)
    {
        if (cg!.CgIs != IFModule.CgIsValue) InternalErrorException.Raise("not CG_IS_VALUE", "inform7/runtime-module/Chapter 7/Command Grammars.w", 342);

        if (CGLines.ListLength(cm, cg) > 0)
        {
            cm.Foundation.LogIf(IFModule.GrammarDa, "Compiling command grammar $G\n", cg);
            cm.Syntax.CurrentSentence = cg.WhereCgCreated;
            CompileGeneral(cm, kit, cg);
        }
    }

    public static void CompileForSubjectGPR(CompilerModule cm, GprKit? kit, CommandGrammar? cg)
    {
        if (cg!.CgIs != IFModule.CgIsSubject) InternalErrorException.Raise("not CG_IS_SUBJECT", "inform7/runtime-module/Chapter 7/Command Grammars.w", 367);
        var subj = cg.SubjUnderstood;
        if (Data(cm, subj)!.UnderstandAsThisSubject != cg)
            InternalErrorException.Raise("link between subject and CG broken", "inform7/runtime-module/Chapter 7/Command Grammars.w", 370);

        cm.Foundation.LogIf(IFModule.GrammarDa, "Parse_name content for $j:\n", subj);
        CompileGeneral(cm, kit, Data(cm, subj)!.UnderstandAsThisSubject);

        for (var infs = InferenceSubjects.NarrowestBroaderSubject(cm, subj);
            infs is not null; infs = InferenceSubjects.NarrowestBroaderSubject(cm, infs))
        {
            if (Data(cm, infs) is not null)
                if (Data(cm, infs)!.UnderstandAsThisSubject is not null)
                {
                    cm.Foundation.LogIf(IFModule.GrammarDa, "And parse_name content inherited from $j:\n", infs);
                    CompileGeneral(cm, kit, Data(cm, infs)!.UnderstandAsThisSubject);
                }
        }
    }

    public static void CompileGeneral(CompilerModule cm, GprKit? kit, CommandGrammar? cg)
    {
        var f = cm.Foundation;
        RTCommandGrammarLines.ListAssertOwnership(cm, cg);
        CommandGrammars.SortCommandGrammar(cm, cg);

        Streams.Indent(f.DebugLog);
        foreach (var cgl in CommandGrammars.SortedLines(cg!))
            if (cgl.CompilationData.SuppressCompilation == 0)
                RTCommandGrammarLines.CompileCgLine(cm, kit, cgl, cg!.CgIs,
                    CommandGrammars.CgIsGenuinelyVerbal(cm, cg));
        Streams.Outdent(f.DebugLog);

        var pack = Package(cm, cg);
        var hl = -1;
        if (cg!.CgIs == IFModule.CgIsCommand) hl = CgIsCommandMdHl;
        if (cg.CgIs == IFModule.CgIsToken) hl = CgIsTokenMdHl;
        if (cg.CgIs == IFModule.CgIsSubject) hl = CgIsSubjectMdHl;
        if (cg.CgIs == IFModule.CgIsValue) hl = CgIsValueMdHl;
        if (cg.CgIs == IFModule.CgIsConsult) hl = CgIsConsultMdHl;
        if (cg.CgIs == IFModule.CgIsPropertyName) hl = CgIsPropertyNameMdHl;
        if (hl >= 0) Hierarchy.ApplyMetadataFromNumber(cm, pack, hl, 1);
        Hierarchy.ApplyMetadataFromNumber(cm, pack, CgAtMdHl,
            (uint)Wordings.FirstWn(Node.GetText(cg.WhereCgCreated)));
        if (cg.CgIs == IFModule.CgIsToken)
            Hierarchy.ApplyMetadataFromRawWording(cm, pack, CgNameMdHl, cg.TokenName);
        if (cg.CgIs == IFModule.CgIsCommand)
        {
            if (Wordings.Nonempty(cg.Command))
                Hierarchy.ApplyMetadataFromWording(cm, pack, CgCommandMdHl, cg.Command);
            for (var i = 0; i < cg.NoAliasedCommands; i++)
            {
                var alias = Hierarchy.PackageWithin(cm, CgCommandAliasesHap, pack);
                Hierarchy.ApplyMetadataFromWording(cm, alias, CgAliasMdHl, cg.AliasedCommand[i]);
            }
        }
        foreach (var cgl in CommandGrammars.SortedLines(cg))
            if (cgl.CompilationData.BelongsToCg is not null)
            {
                var line = Hierarchy.PackageWithin(cm, CgLinesHap, pack);
                cgl.CompilationData.MetadataPackage = line;
                cgl.CompilationData.XrefIname =
                    Hierarchy.MakeInameIn(cm, CgXrefSymbolHl, line);
                Emit.NumericConstant(cm, cgl.CompilationData.XrefIname, 561);

                if (cgl.ResultingAction is not null)
                {
                    var R = Hierarchy.PackageWithin(cm, CgLinesProducingHap,
                        RTActions.Package(cm, cgl.ResultingAction));
                    Hierarchy.ApplyMetadataFromIname(cm, R, CgLineProducingMdHl,
                        cgl.CompilationData.XrefIname);
                }

                var VW = CommandGrammars.GetVerbText(cm, cgl.CompilationData.BelongsToCg);
                if (cgl.ResultingAction is not null)
                    Hierarchy.ApplyMetadataFromIname(cm, line, CgActionMdHl,
                        RTActions.DoubleSharp(cm, cgl.ResultingAction));
                if (Wordings.Nonempty(VW))
                    Hierarchy.ApplyMetadataFromWording(cm, line, CgTrueVerbMdHl, VW);
                var text = Str.New();
                f.WriteTo(text, "%w", cm.Words.Lexer.WordText(cgl.OriginalText));
                Hierarchy.ApplyMetadata(cm, line, CgLineTextMdHl, text);
                Hierarchy.ApplyMetadataFromNumber(cm, line, CgLineAtMdHl,
                    (uint)cgl.OriginalText);
                if (cgl.Reversed != 0)
                    Hierarchy.ApplyMetadataFromNumber(cm, line, CgLineReversedMdHl, 1);
            }
    }
}
