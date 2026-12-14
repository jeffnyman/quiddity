// Ported from Inform 7, if module: Chapter 4/Parse Action Patterns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public const int MiscPapf = 1; // MISC_PAPF
    public const int NoparticiplePapf = 2; // NOPARTICIPLE_PAPF
    public const int MixednounsPapf = 3; // MIXEDNOUNS_PAPF
    public const int WhenPapf = 4; // WHEN_PAPF
    public const int WhenokayPapf = 5; // WHENOKAY_PAPF
    public const int ImmisciblePapf = 6; // IMMISCIBLE_PAPF
    public const int PermitTryingOmission = 1; // PERMIT_TRYING_OMISSION
    public const int ForbidNonconstantActionParameters = 2; // FORBID_NONCONSTANT_ACTION_PARAMETERS
    public const int ScanningAnlOnly = 4; // SCANNING_ANL_ONLY
    public const int SuppressApParsing = 8; // SUPPRESS_AP_PARSING
    public const int ActorRequested = 0; // ACTOR_REQUESTED
    public const int ActorNamed = 1; // ACTOR_NAMED
    public const int ActorExpUniversal = 2; // ACTOR_EXP_UNIVERSAL
    public const int ActorExpPlayer = 3; // ACTOR_EXP_PLAYER
    public const int ActorImpPlayer = 4; // ACTOR_IMP_PLAYER
    public const int NoDefinedPapfValues = 6; // NO_DEFINED_PAPF_VALUES

    public int PapFailureReason; // pap_failure_reason
    public int ParseActionPatternMode; // parse_action_pattern_mode
    public int PrevailingApTense = 0 /* IS_TENSE */; // prevailing_ap_tense
    public Wording PronominalActionWording = Wordings.EmptyWording; // pronominal_action_wording
}

public sealed partial class IFNonterminals
{
    private int IfCanOmitTryingR(Wording w, ref int x, ref object? xp)
    {
        if ((Module!.If.ParseActionPatternMode & IFModule.PermitTryingOmission) != 0) return 1;
        return 0;
    }

    private int IfNonconstantActionContextR(Wording w, ref int x, ref object? xp) =>
        (Module!.If.ParseActionPatternMode & IFModule.ForbidNonconstantActionParameters) != 0 ? 0 : 1;

    private int SApParameterC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: return Preform.FailNonterminal;
            case 1: return Preform.FailNonterminal;
            case 2: x = r[1]; xp = rp[1]; break;
            case 3: x = r[1]; xp = rp[1]; break;
            case 4: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SActionPatternAsValueR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        if (cm.Words.Wordings.MismatchedBrackets(w)) return 0;
        if (cm.Words.Lexer.Word(Wordings.FirstWn(w)) == cm.Words.Vocabulary.OpenBraceV) return 0;
        var saved = ParseActionPatterns.EnterMode(cm, 0);
        ParseActionPatterns.EnterMode(cm, IFModule.PermitTryingOmission);
        ActionPattern? ap = null;
        if (cm.Words.Preform.ParseNtAgainstWordRange(ActionPattern, w) != 0)
        {
            ap = (ActionPattern?)cm.Words.Nonterminals.MostRecentResultP;
            var supposedActor = APClauses.Spec(cm, ap, IFModule.ActorApClause);
            if (supposedActor is not null &&
                Dash.ValidateParameter(cm, supposedActor, cm.If.KPerson) == 0)
            {
                ParseActionPatterns.ExitMode(cm, IFModule.PermitTryingOmission);
                if (cm.Words.Preform.ParseNtAgainstWordRange(ActionPattern, w) != 0)
                    ap = (ActionPattern?)cm.Words.Nonterminals.MostRecentResultP;
                else ap = null;
            }
        }
        ParseActionPatterns.RestoreMode(cm, saved);
        if (ap is not null)
        {
            xp = AConditions.NewActionTESTVALUE(cm, ap, w);
            return 1;
        }
        return 0;
    }

    private int SActionPatternAsConditionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: xp = AConditions.NewActionTESTVALUE(Module!, (ActionPattern?)rp[1], w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SActionPatternAsNegatedConditionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: xp = AConditions.NewActionTESTVALUE(Module!, (ActionPattern?)rp[1], w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SPastActionPatternAsConditionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: xp = AConditions.NewPastActionTESTVALUE(Module!, (ActionPattern?)rp[1], w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SPastActionPatternAsNegatedConditionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: xp = AConditions.NewPastActionTESTVALUE(Module!, (ActionPattern?)rp[1], w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    // Upstream's "Actor requested", "Actor named", "Actor universal" outcomes, shared by the
    // action pattern compositors below.
    private void ApActorRequested(ref int x, ref object? xp, object?[] rp)
    {
        var ap = (ActionPattern?)rp[2];
        APClauses.SetRequest(Module!, ap);
        APClauses.SetSpec(Module!, ap, IFModule.ActorApClause, (ParseNode?)rp[1]);
        x = IFModule.ActorRequested; xp = ap;
    }

    private void ApActorNamed(ref int x, ref object? xp, object?[] rp)
    {
        var ap = (ActionPattern?)rp[2];
        APClauses.ClearRequest(Module!, ap);
        APClauses.SetSpec(Module!, ap, IFModule.ActorApClause, (ParseNode?)rp[1]);
        x = IFModule.ActorNamed; xp = ap;
    }

    private void ApActorUniversal(ref int x, ref object? xp, object?[] rp)
    {
        var ap = (ActionPattern?)rp[1];
        APClauses.MakeActorAnyoneExceptPlayer(Module!, ap);
        x = IFModule.ActorExpUniversal; xp = ap;
    }

    private int ActionPatternC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: ApActorRequested(ref x, ref xp, rp); break;
            case 1: ApActorNamed(ref x, ref xp, rp); break;
            case 2: ApActorUniversal(ref x, ref xp, rp); break;
            case 3: ApActorUniversal(ref x, ref xp, rp); break;
            case 4: x = IFModule.ActorExpPlayer; xp = rp[1]; break;
            case 5: x = IFModule.ActorImpPlayer; xp = rp[1]; break;
            case 6: ApActorNamed(ref x, ref xp, rp); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int WeAreActionPatternC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: ApActorRequested(ref x, ref xp, rp); break;
            case 1: ApActorRequested(ref x, ref xp, rp); break;
            case 2: ApActorNamed(ref x, ref xp, rp); break;
            case 3: ApActorUniversal(ref x, ref xp, rp); break;
            case 4: ApActorUniversal(ref x, ref xp, rp); break;
            case 5: x = IFModule.ActorExpPlayer; xp = rp[1]; break;
            case 6: x = IFModule.ActorExpPlayer; xp = rp[1]; break;
            case 7: x = IFModule.ActorExpPlayer; xp = rp[1]; break;
            case 8: x = IFModule.ActorImpPlayer; xp = rp[1]; break;
            case 9: ApActorNamed(ref x, ref xp, rp); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActionPatternNegatedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: ApActorRequested(ref x, ref xp, rp); break;
            case 1: ApActorRequested(ref x, ref xp, rp); break;
            case 2: ApActorNamed(ref x, ref xp, rp); break;
            case 3: ApActorUniversal(ref x, ref xp, rp); break;
            case 4: ApActorUniversal(ref x, ref xp, rp); break;
            case 5: x = IFModule.ActorExpPlayer; xp = rp[1]; break;
            case 6: x = IFModule.ActorExpPlayer; xp = rp[1]; break;
            case 7: x = IFModule.ActorExpPlayer; xp = rp[1]; break;
            case 8: x = IFModule.ActorImpPlayer; xp = rp[1]; break;
            case 9: ApActorNamed(ref x, ref xp, rp); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActionPatternPastC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: ApActorRequested(ref x, ref xp, rp); break;
            case 1: ApActorNamed(ref x, ref xp, rp); break;
            case 2: ApActorUniversal(ref x, ref xp, rp); break;
            case 3: ApActorUniversal(ref x, ref xp, rp); break;
            case 4: x = IFModule.ActorExpPlayer; xp = rp[1]; break;
            case 5: x = IFModule.ActorExpPlayer; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActionPatternPastNegatedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: ApActorRequested(ref x, ref xp, rp); break;
            case 1: ApActorNamed(ref x, ref xp, rp); break;
            case 2: ApActorUniversal(ref x, ref xp, rp); break;
            case 3: ApActorUniversal(ref x, ref xp, rp); break;
            case 4: x = IFModule.ActorExpPlayer; xp = rp[1]; break;
            case 5: x = IFModule.ActorExpPlayer; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActorDescriptionR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var m = cm.If;
        var lexer = cm.Words.Lexer;
        var voc = cm.Words.Vocabulary;
        if ((m.ParseActionPatternMode & IFModule.PermitTryingOmission) != 0)
        {
            var bl = 0;
            for (var i = Wordings.FirstWn(w); i <= Wordings.LastWn(w); i++)
                if (i > Wordings.FirstWn(w))
                {
                    if (lexer.Word(i) == voc.OpenBracketV) bl++;
                    if (lexer.Word(i) == voc.CloseBracketV) bl--;
                    if (bl == 0 && cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.ProbableParticiple, Wordings.OneWord(i)) != 0)
                    {
                        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKind, Wordings.UpTo(w, i - 1)) != 0) continue;
                        ParseNode? tryStem = null;
                        var oldState = ParseActionPatterns.EnterMode(cm, IFModule.SuppressApParsing);
                        if (cm.Words.Preform.ParseNtAgainstWordRange(SApParameter, Wordings.UpTo(w, i - 1)) != 0)
                            tryStem = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                        ParseActionPatterns.RestoreMode(cm, oldState);
                        var k = 0;
                        var stem = Wordings.UpTo(w, i - 1);
                        for (var j = Wordings.FirstWn(stem); j <= Wordings.LastWn(stem); j++)
                            if (voc.TestFlags(j, (uint)ValuesModule.ActionParticipleMc) != 0) k++;
                        if (k > 0) continue;
                        var I = Rvalues.ToObjectInstance(cm, tryStem);
                        if (I is not null)
                        {
                            var N = Instances.GetNoun(cm, I);
                            if (Nouns.NominativeSingularIncludes(cm.Linguistics, N, lexer.Word(i))) continue;
                        }
                        if (Lvalues.GetStorageForm(cm, tryStem) == (uint)CoreModule.LocalVariableNt ||
                            Lvalues.GetStorageForm(cm, tryStem) == (uint)CoreModule.NonlocalVariableNt ||
                            Node.Is(tryStem, (uint)CoreModule.ConstantNt) ||
                            Specifications.IsDescription(cm, tryStem) != 0)
                        {
                            xp = tryStem;
                            return i - 1;
                        }
                    }
                }
        }
        return 0;
    }

    private int ApThreePresentR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        if ((cm.If.ParseActionPatternMode & IFModule.SuppressApParsing) != 0) return 0;
        var saved = ParseActionPatterns.ChangeTense(cm, Lcon.IsTense);
        var ap = ParseActionPatterns.LevelThree(cm, w);
        ParseActionPatterns.RestoreTense(cm, saved);
        if (ap is not null) { xp = ap; return 1; }
        return 0;
    }

    private int ApThreePastR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        if ((cm.If.ParseActionPatternMode & IFModule.SuppressApParsing) != 0) return 0;
        var saved = ParseActionPatterns.ChangeTense(cm, Lcon.HasbeenTense);
        var ap = ParseActionPatterns.LevelThree(cm, w);
        ParseActionPatterns.RestoreTense(cm, saved);
        if (ap is not null) { xp = ap; return 1; }
        return 0;
    }

    private int ApFourPronominalC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int ApFiveC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var m = cm.If;
        switch (r[0])
        {
            case 0:
                {
                    var ap = (ActionPattern?)rp[1];
                    APClauses.SetSpec(cm, ap, IFModule.WhenApClause, (ParseNode?)rp[2]);
                    if (m.PapFailureReason == IFModule.MiscPapf) m.PapFailureReason = IFModule.WhenokayPapf;
                    xp = ap;
                    break;
                }
            case 1: x = r[1]; xp = rp[1]; break;
            case 2:
                m.PapFailureReason = IFModule.WhenokayPapf;
                return 0;
            case 3:
                if (m.PapFailureReason != IFModule.WhenokayPapf) m.PapFailureReason = IFModule.WhenPapf;
                return 0;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ApFiveConditionR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var m = cm.If;
        StackFrame? phsf = null;
        if (Frames.CurrentStackFrame(cm) is null) phsf = Frames.NewNonphrasal(cm);
        SharedVariables.AppendAccessList(cm,
            Frames.GetSharedVariableAccessList(cm), m.AllNonemptyStackedActionVars);
        cm.Foundation.LogIf(IFModule.ActionPatternParsingDa, "A when clause <%W> is suspected.\n", w);
        ParseNode? whenCond = null;
        var s = m.PapFailureReason;
        var saved = ParseActionPatterns.ExitMode(cm, IFModule.PermitTryingOmission);
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SCondition, w) != 0)
            whenCond = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
        m.PapFailureReason = s;
        ParseActionPatterns.RestoreMode(cm, saved);
        if (phsf is not null) Frames.RemoveNonphraseStackFrame(cm);
        if (whenCond is not null && Dash.ValidateConditionalClause(cm, whenCond) != 0)
        {
            cm.Foundation.LogIf(IFModule.ActionPatternParsingDa, "When clause validated: $P.\n", whenCond);
            xp = whenCond;
            return 1;
        }
        return 0;
    }

    private int ApSixR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var m = cm.If;
        if (cm.Words.Wordings.MismatchedBrackets(w)) return 0;
        if ((m.ParseActionPatternMode & IFModule.ScanningAnlOnly) != 0)
        {
            var unusedSense = 0;
            var list = ActionNameLists.Parse(cm, w, m.PrevailingApTense, ref unusedSense);
            if (list is null) return 0;
            var ap = ActionPatterns.New(cm, w)!;
            ap.ActionList = list;
            xp = ap;
            return 1;
        }
        else
        {
            cm.Foundation.LogIf(IFModule.ActionPatternParsingDa, "Parsing action pattern: %W\n", w);
            Streams.Indent(cm.Foundation.DebugLog);
            var ap = ParseClauses.ApSeven(cm, w);
            cm.Foundation.LogIf(IFModule.ActionPatternParsingDa, "Level Seven on %W gives $A\n", w, ap);
            Streams.Outdent(cm.Foundation.DebugLog);
            if (ap is not null) { xp = ap; return 1; }
        }
        return 0;
    }
}

public static partial class ParseActionPatterns
{
    public static int EnterMode(CompilerModule cm, int pm)
    {
        var was = cm.If.ParseActionPatternMode;
        cm.If.ParseActionPatternMode |= pm;
        return was;
    }

    public static int ExitMode(CompilerModule cm, int pm)
    {
        var was = cm.If.ParseActionPatternMode;
        if ((cm.If.ParseActionPatternMode & pm) != 0)
            cm.If.ParseActionPatternMode -= pm;
        return was;
    }

    public static void RestoreMode(CompilerModule cm, int saved) => cm.If.ParseActionPatternMode = saved;

    public static int ChangeTense(CompilerModule cm, int tense)
    {
        var saved = cm.If.PrevailingApTense;
        cm.If.PrevailingApTense = tense;
        return saved;
    }

    public static void RestoreTense(CompilerModule cm, int saved) => cm.If.PrevailingApTense = saved;

    public static int CurrentTense(CompilerModule cm) => cm.If.PrevailingApTense;

    public static ActionNameList? ListOfActionsOnly(CompilerModule cm, Wording W, ref int anyone)
    {
        anyone = 0;
        ActionNameList? anl = null;
        var saved = EnterMode(cm, IFModule.PermitTryingOmission + IFModule.ScanningAnlOnly);
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.ActionPattern, W) != 0)
        {
            var ap = (ActionPattern)cm.Words.Nonterminals.MostRecentResultP!;
            anl = ap.ActionList;
            if (ActionNameLists.Nonempty(cm, anl) != 0 && cm.Words.Nonterminals.MostRecentResult == IFModule.ActorExpUniversal)
                anyone = 1;
        }
        RestoreMode(cm, saved);
        return anl;
    }

    public static ActionPattern? LevelThree(CompilerModule cm, Wording W)
    {
        var m = cm.If;
        // PAP failure reason: no participle
        if (Wordings.Empty(W)) InternalErrorException.Raise("PAP on illegal word range", "inform7/if-module/Chapter 4/Parse Action Patterns.w", 363);
        if (cm.Words.Lexer.Word(Wordings.FirstWn(W)) == cm.Words.Vocabulary.OpenBraceV) return null;
        var d = cm.Words.Vocabulary.DisjunctionOfFlags(W);
        if (CurrentTense(cm) == Lcon.IsTense &&
            (d & (uint)(ValuesModule.ActionParticipleMc + ValuesModule.NamedApMc)) == 0)
        {
            m.PapFailureReason = IFModule.NoparticiplePapf;
            return null;
        }
        cm.Foundation.LogIf(IFModule.ActionPatternParsingDa, "Parse action pattern (tense %d): %W\n",
            CurrentTense(cm), W);
        var duration = Occurrence.Parse(cm.Linguistics, W);
        if (duration is not null) W = Occurrence.UnusedWording(duration);
        m.PapFailureReason = IFModule.MiscPapf;
        var ap = LevelFour(cm, W);
        if (ap is not null) ap.Duration = duration;
        cm.Foundation.LogIf(IFModule.ActionPatternParsingDa, "PAP result (pfr %d): $A\n", m.PapFailureReason, ap);
        return ap;
    }

    public static ActionPattern? LevelFour(CompilerModule cm, Wording W)
    {
        var m = cm.If;
        if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.ApFourPronominal, W) != 0)
        {
            if (Wordings.Nonempty(m.PronominalActionWording))
            {
                cm.Foundation.LogIf(IFModule.ActionPatternParsingDa, "Pronominal is %W\n", W);
                if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.ApFive, m.PronominalActionWording) != 0)
                    return (ActionPattern?)cm.Words.Nonterminals.MostRecentResultP;
            }
        }
        else
        {
            if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.ApFive, W) != 0)
            {
                m.PronominalActionWording = W;
                cm.Foundation.LogIf(IFModule.ActionPatternParsingDa, "Set pronominal to: %W\n", W);
                return (ActionPattern?)cm.Words.Nonterminals.MostRecentResultP;
            }
        }
        return null;
    }
}
