// Ported from Inform 7, if module: Chapter 5/Command Grammars.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>command_grammar</c>.</summary>
public sealed class CommandGrammar : Allocated
{
    public int CgIs;
    public ParseNode? WhereCgCreated;
    public DeterminationType CgType = new();
    public CgLine? FirstLine;
    public CgLine? SortedFirstLine;
    public int Slashed;
    public int Determined;
    public Wording Command;
    public Wording[] AliasedCommand = new Wording[32];
    public int NoAliasedCommands;
    public Wording TokenName;
    public InferenceSubject? SubjUnderstood;
    public Kind? KindUnderstood;
    public Property? PrnUnderstood;
    public CgCompilationData CompilationData = new();
}

public sealed partial class IFModule
{
    public const int CgIsCommand = 1; // CG_IS_COMMAND
    public const int CgIsToken = 2; // CG_IS_TOKEN
    public const int CgIsSubject = 3; // CG_IS_SUBJECT
    public const int CgIsValue = 4; // CG_IS_VALUE
    public const int CgIsConsult = 5; // CG_IS_CONSULT
    public const int CgIsPropertyName = 6; // CG_IS_PROPERTY_NAME
    public const int MaxAliasedCommands = 32; // MAX_ALIASED_COMMANDS
    public const int MaxLinesPerGrammar = 32; // MAX_LINES_PER_GRAMMAR

    public CommandGrammar? ConsultationGv; // consultation_gv
}

public static partial class CommandGrammars
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 5/Command Grammars.w", line);

    // Upstream's LOOP_THROUGH_UNSORTED_CG_LINES.
    internal static IEnumerable<CgLine> UnsortedLines(CommandGrammar cg)
    {
        for (var cgl = cg.FirstLine; cgl is not null; cgl = cgl.NextLine) yield return cgl;
    }

    // Upstream's LOOP_THROUGH_SORTED_CG_LINES.
    internal static IEnumerable<CgLine> SortedLines(CommandGrammar cg)
    {
        for (var cgl = cg.SortedFirstLine; cgl is not null; cgl = cgl.SortedNextLine) yield return cgl;
    }

    // Upstream's PARSING_DATA_FOR_SUBJ.
    internal static ParsingData ParsingDataForSubj(CompilerModule cm, InferenceSubject? subj) =>
        (ParsingData)subj!.AdditionalDataForFeatures[cm.If.ParsingFeature!.AllocationId]!;

    public static CommandGrammar? CgNew(CompilerModule cm, int cgIs)
    {
        var cg = cm.Foundation.Memory.Create<CommandGrammar>();
        cg.Command = Wordings.EmptyWording;
        cg.FirstLine = null;
        cg.CgType = DeterminationTypes.New(cm)!;
        cg.CgIs = cgIs;
        cg.TokenName = Wordings.EmptyWording;
        cg.NoAliasedCommands = 0;
        cg.SortedFirstLine = null;
        cg.SubjUnderstood = null;
        cg.KindUnderstood = null;
        cg.PrnUnderstood = null;
        cg.WhereCgCreated = cm.Syntax.CurrentSentence;
        cg.Slashed = 0;
        cg.Determined = 0;
        cg.CompilationData = RTCommandGrammars.NewCompilationData(cm, cg)!;
        return cg;
    }

    public static void Log(CompilerModule cm, CommandGrammar? cg)
    {
        var f = cm.Foundation;
        f.Log("<CG%d:", cg!.AllocationId);
        switch (cg.CgIs)
        {
            case IFModule.CgIsCommand:
                if (Wordings.Empty(cg.Command)) f.Log("command=no-verb verb");
                else f.Log("command=%W", cg.Command);
                break;
            case IFModule.CgIsToken: f.Log("token=%W", cg.TokenName); break;
            case IFModule.CgIsSubject: f.Log("subject=$j", cg.SubjUnderstood); break;
            case IFModule.CgIsValue: f.Log("value=%u", cg.KindUnderstood); break;
            case IFModule.CgIsConsult: f.Log("consult"); break;
            case IFModule.CgIsPropertyName: f.Log("property=$Y", cg.PrnUnderstood); break;
            default: f.Log("<unknown>"); break;
        }
        f.Log(">");
    }

    public static Wording GetVerbText(CompilerModule cm, CommandGrammar? cg) => cg!.Command;

    public static int CgIsGenuinelyVerbal(CompilerModule cm, CommandGrammar? cg)
    {
        if (cg!.CgIs == IFModule.CgIsCommand && Wordings.Nonempty(cg.Command))
            return 1;
        return 0;
    }

    public static CommandGrammar? ForCommandVerb(CompilerModule cm, Wording W)
    {
        foreach (var cg in cm.Foundation.Memory.LoopOver<CommandGrammar>())
            if (cg.CgIs == IFModule.CgIsCommand)
            {
                if (Wordings.Empty(W))
                {
                    if (Wordings.Empty(cg.Command)) return cg;
                }
                else
                {
                    if (cm.Words.Wordings.Match(cg.Command, W)) return cg;
                    for (var i = 0; i < cg.NoAliasedCommands; i++)
                        if (cm.Words.Wordings.Match(cg.AliasedCommand[i], W))
                            return cg;
                }
            }
        return null;
    }

    public static CommandGrammar? ForCommandVerbCreating(CompilerModule cm, Wording W)
    {
        var cg = ForCommandVerb(cm, W);
        if (cg is not null) return cg;
        cg = CgNew(cm, IFModule.CgIsCommand)!;
        cg.Command = W;
        if (Wordings.Empty(W))
        {
            cm.Foundation.LogIf(IFModule.GrammarDa, "CG%d is the no verb verb\n", cg.AllocationId);
            cm.Core.GlobalCompilationSettings.NoVerbVerbExists = 1;
        }
        else
        {
            cm.Foundation.LogIf(IFModule.GrammarDa, "CG%d is the command verb %W\n", cg.AllocationId, W);
        }
        return cg;
    }

    public static void AddAlias(CompilerModule cm, CommandGrammar? cg, Wording W)
    {
        if (cg is null) InternalErrorException.Raise("add alias to null CG", "inform7/if-module/Chapter 5/Command Grammars.w", 181);
        if (cg!.CgIs != IFModule.CgIsCommand) InternalErrorException.Raise("add alias to non-command CG", "inform7/if-module/Chapter 5/Command Grammars.w", 182);
        if (cg.NoAliasedCommands == IFModule.MaxAliasedCommands)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_TooManyAliases", 184),
                "this 'understand the command ... as ...' makes too many aliases " +
                "for the same command",
                "exceeding the limit of 32.");
        }
        else
        {
            cg.AliasedCommand[cg.NoAliasedCommands++] = W;
            cm.Foundation.LogIf(IFModule.GrammarDa, "Adding alias '%W' to CG%d '%W'\n", W,
                cg.AllocationId, cg.Command);
        }
    }

    public static void RemoveCommand(CompilerModule cm, CommandGrammar? cg, Wording W)
    {
        var f = cm.Foundation;
        if (cg is null)
            InternalErrorException.Raise("tried to detach alias command from null CG", "inform7/if-module/Chapter 5/Command Grammars.w", 203);
        if (cg!.CgIs != IFModule.CgIsCommand)
            InternalErrorException.Raise("tried to detach alias command from non-command CG", "inform7/if-module/Chapter 5/Command Grammars.w", 205);
        f.LogIf(IFModule.GrammarDa, "Detaching verb '%W' from grammar\n", W);
        if (cm.Words.Wordings.Match(cg.Command, W))
        {
            f.LogIf(IFModule.GrammarDa, "Detached verb is the head-verb\n");
            if (cg.NoAliasedCommands == 0)
            {
                cg.FirstLine = null;
                f.LogIf(IFModule.GrammarDa, "Which had no aliases: clearing grammar to NULL\n");
            }
            else
            {
                cg.Command = cg.AliasedCommand[--cg.NoAliasedCommands];
                f.LogIf(IFModule.GrammarDa, "Which had aliases: making new head-verb '%W'\n",
                    cg.Command);
            }
        }
        else
        {
            f.LogIf(IFModule.GrammarDa, "Detached verb is one of the aliases\n");
            for (var i = 0; i < cg.NoAliasedCommands; i++)
            {
                if (cm.Words.Wordings.Match(cg.AliasedCommand[i], W))
                {
                    for (var j = i; j < cg.NoAliasedCommands - 1; j++)
                        cg.AliasedCommand[j] = cg.AliasedCommand[j + 1];
                    cg.NoAliasedCommands--;
                    break;
                }
            }
        }
    }

    public static void RemoveAction(CompilerModule cm, CommandGrammar? cg, ActionName? an)
    {
        if (cg!.CgIs == IFModule.CgIsCommand)
            CGLines.ListRemove(cm, cg, an);
    }

    public static CommandGrammar? NewNamedToken(CompilerModule cm, Wording W)
    {
        var cg = NamedTokenByName(cm, W);
        if (cg is null)
        {
            cg = CgNew(cm, IFModule.CgIsToken)!;
            cg.TokenName = W;
        }
        return cg;
    }

    public static CommandGrammar? NamedTokenByName(CompilerModule cm, Wording W)
    {
        foreach (var cg in cm.Foundation.Memory.LoopOver<CommandGrammar>())
            if (cg.CgIs == IFModule.CgIsToken && cm.Words.Wordings.Match(W, cg.TokenName))
                return cg;
        return null;
    }

    public static void NewTranslatedToken(CompilerModule cm, Wording W, ParseNode? id)
    {
        var cg = NamedTokenByName(cm, W);
        if (cg is not null)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_GrammarTranslatedAlready", 273),
                "this grammar token has already been translated",
                "so there must be some duplication somewhere.");
            return;
        }
        cg = NewNamedToken(cm, W);
        RTCommandGrammars.SetCGISTOKENIdentifier(cm, cg, Node.GetText(id));
    }

    public static CommandGrammar? ForSubject(CompilerModule cm, InferenceSubject? subj)
    {
        if (ParsingDataForSubj(cm, subj).UnderstandAsThisSubject is not null)
            return ParsingDataForSubj(cm, subj).UnderstandAsThisSubject;
        var cg = CgNew(cm, IFModule.CgIsSubject)!;
        ParsingDataForSubj(cm, subj).UnderstandAsThisSubject = cg;
        cg.SubjUnderstood = subj;
        return cg;
    }

    public static CommandGrammar? ForKind(CompilerModule cm, Kind? K)
    {
        if (K is null) InternalErrorException.Raise("cannot get CG for null kind", "inform7/if-module/Chapter 5/Command Grammars.w", 328);
        if (GetParsingGrammar(cm, K) is not null)
            return GetParsingGrammar(cm, K);
        var cg = CgNew(cm, IFModule.CgIsValue)!;
        if (KindsBehaviour.IsObject(cm.Kinds, K)) InternalErrorException.Raise("cannot set CG for K_object", "inform7/if-module/Chapter 5/Command Grammars.w", 332);
        if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
            InternalErrorException.Raise("object kinds should not have a CG_IS_VALUE grammar", "inform7/if-module/Chapter 5/Command Grammars.w", 334);
        K!.Construct!.UnderstandAsValues = cg;
        cg.KindUnderstood = K;
        return cg;
    }

    public static CommandGrammar? GetParsingGrammar(CompilerModule cm, Kind? K)
    {
        if (K is null) return null;
        if (KindsBehaviour.IsObject(cm.Kinds, K)) InternalErrorException.Raise("cannot get CG for K_object", "inform7/if-module/Chapter 5/Command Grammars.w", 342);
        return (CommandGrammar?)K.Construct!.UnderstandAsValues;
    }

    public static void PrepareConsultationCg(CompilerModule cm) => cm.If.ConsultationGv = null;

    public static CommandGrammar? GetConsultationCg(CompilerModule cm)
    {
        if (cm.If.ConsultationGv is null) cm.If.ConsultationGv = CgNew(cm, IFModule.CgIsConsult);
        return cm.If.ConsultationGv;
    }

    public static CommandGrammar? ForPrn(CompilerModule cm, Property? prn)
    {
        if (EitherOrProperties.GetParsingGrammar(cm, prn) is not null)
            return EitherOrProperties.GetParsingGrammar(cm, prn);
        var cg = CgNew(cm, IFModule.CgIsPropertyName)!;
        EitherOrProperties.SetParsingGrammar(cm, prn, cg);
        cg.PrnUnderstood = prn;
        return cg;
    }

    public static int IsEmpty(CompilerModule cm, CommandGrammar? cg)
    {
        if (cg is null || cg.FirstLine is null) return 1;
        return 0;
    }

    public static void AddLine(CompilerModule cm, CommandGrammar? cg, CgLine? cgl)
    {
        cm.Foundation.LogIf(IFModule.GrammarDa, "$G + line: $g\n", cg, cgl);
        if (cg!.CgIs == IFModule.CgIsCommand &&
            CGLines.ListLength(cm, cg) >= IFModule.MaxLinesPerGrammar)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_TooManyGrammarLines", 407),
                "this command verb now has too many Understand possibilities",
                "that is, there are too many 'Understand \"whatever ...\" as ...' " +
                "which share the same initial word 'whatever'. The best way to " +
                "get around this is to try to consolidate some of those lines " +
                "together, perhaps by using slashes to combine alternative " +
                "wordings, or by defining new grammar tokens [in square brackets].");
        }
        else
        {
            CGLines.ListAdd(cm, cg, cgl);
        }
    }

    public static Kind? GetKindMatched(CompilerModule cm, CommandGrammar? cg) =>
        DeterminationTypes.GetSingleKind(cm, cg!.CgType);

    public static void Prepare(CompilerModule cm)
    {
        var f = cm.Foundation;
        f.DebuggingLog.NewStage(Str.Literal("Slashing command grammar"));
        foreach (var cg in f.Memory.LoopOver<CommandGrammar>())
            if (cg.Slashed == 0 && cg.FirstLine is not null)
            {
                f.LogIf(IFModule.GrammarConstructionDa, "Slashing $G\n", cg);
                CGLines.Slash(cm, cg);
                cg.Slashed = 1;
            }
        f.DebuggingLog.NewStage(Str.Literal("Determining command grammar"));
        foreach (var cg in f.Memory.LoopOver<CommandGrammar>())
            Determine(cm, cg, 0);
    }

    public static ParseNode? Determine(CompilerModule cm, CommandGrammar? cg, int depth)
    {
        var f = cm.Foundation;
        cm.Syntax.CurrentSentence = cg!.WhereCgCreated;
        // If this CG produces a value we have determined already, return that
        if (cg.Determined != 0) return DeterminationTypes.GetSingleTerm(cm, cg.CgType);
        // If recursion went impossibly deep, the CG grammar must be ill-founded
        if (depth > f.Memory.NumberCreated<CommandGrammar>())
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_GrammarIllFounded", 484),
                "grammar tokens are not allowed to be defined in terms of themselves",
                "either directly or indirectly.");
            return null;
        }

        f.LogIf(IFModule.GrammarConstructionDa, "Determining $G\n", cg);
        Streams.Indent(f.DebugLog);
        foreach (var cgl in UnsortedLines(cg))
            CGLines.CglDetermine(cm, cgl, cg, depth);
        Streams.Outdent(f.DebugLog);
        ParseNode? specUnion = null;
        // Take the union of the single-term results of each line
        f.LogIf(IFModule.GrammarConstructionDa, "Taking union on $G\n", cg);
        Streams.Indent(f.DebugLog);
        var firstFlag = true;
        foreach (var cgl in UnsortedLines(cg))
        {
            var specOfLine = DeterminationTypes.GetSingleTerm(cm, cgl.CglType);
            if (firstFlag)
            {
                specUnion = specOfLine;
                firstFlag = false;
            }
            else
            {
                if (specUnion is null && specOfLine is null)
                    continue;

                if (specUnion is not null && specOfLine is not null)
                {
                    if (Dash.CompatibleWithDescription(cm, specUnion, specOfLine) == Quiddity.Kinds.Kinds.AlwaysMatch)
                    {
                        specUnion = specOfLine;
                        continue;
                    }
                    if (Dash.CompatibleWithDescription(cm, specOfLine, specUnion) == Quiddity.Kinds.Kinds.AlwaysMatch)
                    {
                        continue;
                    }
                }
                // Issue a problem for inconsistent token outcomes
                if (cg.CgIs == IFModule.CgIsConsult ||
                    cg.CgIs == IFModule.CgIsSubject ||
                    cg.CgIs == IFModule.CgIsCommand ||
                    cg.CgIs == IFModule.CgIsValue) continue;
                cm.Syntax.CurrentSentence = cgl.WhereGrammarSpecified;
                f.Log("Offending CGL is $g in $G\n", cgl, cg);
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_MixedOutcome", 539),
                    "grammar tokens must have the same outcome whatever the way they are reached",
                    "so writing a line like 'Understand \"within\" or \"next to [something]\" " +
                    "as \"[my token]\" must be wrong: one way it produces a thing, the other " +
                    "way it doesn't.");
                specUnion = null;
                break;
            }
        }
        Streams.Outdent(f.DebugLog);
        f.LogIf(IFModule.GrammarConstructionDa, "Result is $P\n", specUnion);

        cg.Determined = 1;
        DeterminationTypes.SetSingleTerm(cm, cg.CgType, specUnion);
        return specUnion;
    }

    public static void SortCommandGrammar(CompilerModule cm, CommandGrammar? cg)
    {
        if (cg!.SortedFirstLine is null)
            cg.SortedFirstLine = CGLines.ListSort(cm, cg);
    }
}
