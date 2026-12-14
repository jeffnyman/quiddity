// Ported from Inform 7, assertions module: Chapter 5/Phrase Type Data.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsOps = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>id_type_token</c>.</summary>
public sealed class IdTypeToken
{
    public int Construct;
    public Wording TokenName;
    public ParseNode? ToMatch;
    public Kind? TokenKind;
}

/// <summary>Upstream's <c>say_details</c>.</summary>
public sealed class SayDetails
{
    public int SayPhrase;
    public int SayPhraseRunningOn;
    public int SayPhraseStreamPosition;
    public int SayPhraseStreamTokenAt;
    public int SayPhraseStreamClosingTokenAt;
    public int SayControlStructure;
}

/// <summary>Upstream's <c>inline_details</c>.</summary>
public sealed class InlineDetails
{
    public int InvokedInlineNotAsCall;
    public int LetPhrase;
    public int AssignmentPhrase;
    public int OffsetAssignmentPhrase;
    public int ArithmeticalOperation;
    public int BlockFollows;
    public WideText OnlyInLoop;
}

/// <summary>Upstream's <c>id_type_data</c>.</summary>
public sealed class IdTypeData
{
    public Wording RegistrationText;
    public int[] WordSequence = new int[32];
    public int NoWords;
    public IdTypeToken[] TokenSequence = CArrays.New<IdTypeToken>(10);
    public int NoTokens;
    public int MannerOfReturn;
    public Kind? ReturnKind;
    public IdOptionsData OptionsData = new();
    public SayDetails AsSay = new();
    public InlineDetails AsInline = new();
    public int NowDeprecated;
}

public sealed partial class AssertionsModule
{
    public const int MaxTokensPerPhrase = 10; // MAX_TOKENS_PER_PHRASE
    public const int MaxWordsPerPhrase = 32; // MAX_WORDS_PER_PHRASE
    public const int ErroneousIdtc = 0; // ERRONEOUS_IDTC
    public const int StandardIdtc = 1; // STANDARD_IDTC
    public const int NewLocalIdtc = 2; // NEW_LOCAL_IDTC
    public const int OldLocalIdtc = 3; // OLD_LOCAL_IDTC
    public const int ConditionIdtc = 4; // CONDITION_IDTC
    public const int StorageIdtc = 5; // STORAGE_IDTC
    public const int TableRefIdtc = 6; // TABLE_REF_IDTC
    public const int KindNameIdtc = 7; // KIND_NAME_IDTC
    public const int VoidIdtc = 8; // VOID_IDTC
    public const int NoSayCs = 0; // NO_SAY_CS
    public const int IfSayCs = 1; // IF_SAY_CS
    public const int OtherwiseSayCs = 2; // OTHERWISE_SAY_CS
    public const int OtherwiseIfSayCs = 3; // OTHERWISE_IF_SAY_CS
    public const int EndIfSayCs = 4; // END_IF_SAY_CS
    public const int SspNone = 0; // SSP_NONE
    public const int SspStart = 1; // SSP_START
    public const int SspMiddle = 2; // SSP_MIDDLE
    public const int SspEnd = 3; // SSP_END
    public const int NotALetPhrase = 0; // NOT_A_LET_PHRASE
    public const int AssignmentLetPhrase = 1; // ASSIGNMENT_LET_PHRASE
    public const int EquationLetPhrase = 2; // EQUATION_LET_PHRASE
    public const int DontKnowMor = 1; // DONT_KNOW_MOR
    public const int DecidesNothingMor = 2; // DECIDES_NOTHING_MOR
    public const int DecidesValueMor = 3; // DECIDES_VALUE_MOR
    public const int DecidesConditionMor = 4; // DECIDES_CONDITION_MOR
    public const int DecidesNothingAndReturnsMor = 5; // DECIDES_NOTHING_AND_RETURNS_MOR
    public const int NotASayPhrase = 0; // NOT_A_SAY_PHRASE
    public const int AMiscellaneousSayPhrase = 1; // A_MISCELLANEOUS_SAY_PHRASE
    public const int ThePrimordialSayPhrase = 2; // THE_PRIMORDIAL_SAY_PHRASE
    public const int NoBlockFollows = 0; // NO_BLOCK_FOLLOWS
    public const int MiscellaneousBlockFollows = 1; // MISCELLANEOUS_BLOCK_FOLLOWS
    public const int ConditionalBlockFollows = 2; // CONDITIONAL_BLOCK_FOLLOWS
    public const int LoopBodyBlockFollows = 3; // LOOP_BODY_BLOCK_FOLLOWS
    public const int PastePhraseFormat = 1; // PASTE_PHRASE_FORMAT
    public const int IndexPhraseFormat = 2; // INDEX_PHRASE_FORMAT

    public int FirstSayMade; // first_say_made
    public int NoLetsMade; // no_lets_made
}

public static partial class IDTypeData
{
    public static IdTypeData? New(CompilerModule cm)
    {
        var idtd = new IdTypeData
        {
            RegistrationText = Wordings.EmptyWording,
            MannerOfReturn = AssertionsModule.DecidesNothingMor,
            ReturnKind = null,
            NoWords = 0,
            NoTokens = 0,
            AsSay = NewSayDetails(cm)!,
            AsInline = NewInlineDetails(cm)!,
            NowDeprecated = 0,
            OptionsData = PhraseOptions.New(cm, Wordings.EmptyWording)!,
        };
        return idtd;
    }

    public static void SetSpec(CompilerModule cm, IdTypeToken? idtt, ParseNode? spec)
    {
        idtt!.ToMatch = spec;
        idtt.TokenKind = Specifications.ToKind(cm, spec);
    }

    public static Kind? TokenKind(CompilerModule cm, IdTypeData? idtd, int i) =>
        idtd!.TokenSequence[i].TokenKind;

    public static void SubstituteSpec(CompilerModule cm, IdTypeData? idtd, int i, Kind?[] declarations)
    {
        var changed = false;
        var substituted = KindsOps.Substitute(cm.Kinds, idtd!.TokenSequence[i].TokenKind, declarations, ref changed, true);
        if (changed)
            idtd.TokenSequence[i].ToMatch = Specifications.FromKind(cm, substituted);
    }

    public static void SetMor(CompilerModule cm, IdTypeData? idtd, int mor, Kind? K)
    {
        idtd!.MannerOfReturn = mor;
        idtd.ReturnKind = K;
    }

    public static int GetMor(CompilerModule cm, IdTypeData? idtd) => idtd!.MannerOfReturn;

    public static Kind? GetReturnKind(CompilerModule cm, IdTypeData? idtd)
    {
        switch (idtd!.MannerOfReturn)
        {
            case AssertionsModule.DecidesConditionMor: return cm.Kinds.KTruthState;
            case AssertionsModule.DecidesValueMor: return idtd.ReturnKind;
        }
        return null;
    }

    public static string? DescribeMannerOfReturn(CompilerModule cm, int mor, IdTypeData? idtd, ref Kind? K)
    {
        switch (mor)
        {
            case AssertionsModule.DecidesNothingMor: return "no value resulting";
            case AssertionsModule.DecidesValueMor:
                if ((idtd is not null) && (idtd.ReturnKind is not null)) K = idtd.ReturnKind;
                return "a phrase to decide a value";
            case AssertionsModule.DecidesConditionMor: return "a phrase to make a decision";
            case AssertionsModule.DecidesNothingAndReturnsMor:
                return "a phrase providing an outcome to a rulebook";
        }
        return "some phrase";
    }

    public static Kind? Kind(CompilerModule cm, IdTypeData? idtd)
    {
        var argumentKinds = new Kind?[AssertionsModule.MaxTokensPerPhrase];
        for (var i = 0; i < idtd!.NoTokens; i++)
            argumentKinds[i] = TokenKind(cm, idtd, i);
        var R = GetReturnKind(cm, idtd);
        return KindsOps.FunctionKind(cm.Kinds, idtd.NoTokens, argumentKinds, R);
    }

    public static int ContainsVariables(CompilerModule cm, IdTypeData? idtd) =>
        KindsOps.Contains(Kind(cm, idtd), cm.Kinds.ConKindVariable) ? 1 : 0;

    public static int TokenContainsVariable(CompilerModule cm, IdTypeData? idtd, int v)
    {
        for (var i = 0; i < idtd!.NoTokens; i++)
            if (KindsBehaviour.InvolvesVar(cm.Kinds, TokenKind(cm, idtd, i), v))
                return 1;
        return 0;
    }

    public static int GetNoTokens(CompilerModule cm, IdTypeData? idtd) => idtd!.NoTokens;

    public static int IndexOfTokenCreatingAVariable(CompilerModule cm, IdTypeData? idtd)
    {
        for (var i = 0; i < idtd!.NoTokens; i++)
            if (idtd.TokenSequence[i].Construct == AssertionsModule.NewLocalIdtc)
                return i;
        return -1;
    }

    public static int PreambleRequiresPropertyValue(CompilerModule cm, IdTypeData? idtd)
    {
        for (var i = 0; i < idtd!.NoTokens; i++)
            if (Lvalues.GetStorageForm(cm, idtd.TokenSequence[i].ToMatch) == (uint)CoreModule.PropertyValueNt)
                return 0;
        return 1;
    }

    public static int Deprecated(CompilerModule cm, IdTypeData? idtd) => idtd!.NowDeprecated;

    public static void DeprecatePhrase(CompilerModule cm, IdTypeData? idtd) => idtd!.NowDeprecated = 1;

    public static int Comparison(CompilerModule cm, IdTypeData? phtd1, IdTypeData? phtd2)
    {
        if (phtd1 == phtd2) return AssertionsModule.EqualPh;
        {
            var i = InlineTypeDataComparison(cm, phtd1, phtd2);
            if (i != AssertionsModule.EqualPh) return i;
        }
        {
            var fw1 = phtd1!.NoWords - phtd1.NoTokens;
            var fw2 = phtd2!.NoWords - phtd2.NoTokens;
            if (fw1 > fw2) return AssertionsModule.BeforePh;
            if (fw1 < fw2) return AssertionsModule.AfterPh;
        }
        {
            if (phtd1.NoTokens > phtd2.NoTokens) return AssertionsModule.BeforePh;
            if (phtd1.NoTokens < phtd2.NoTokens) return AssertionsModule.AfterPh;
        }
        {
            var lexer = cm.Words.Lexer;
            for (var i = 0; i < phtd1.NoWords; i++)
            {
                if (phtd1.WordSequence[i] < AssertionsModule.MaxTokensPerPhrase)
                {
                    if (phtd2.WordSequence[i] >= AssertionsModule.MaxTokensPerPhrase)
                        return AssertionsModule.AfterPh;
                }
                else
                {
                    if (phtd2.WordSequence[i] < AssertionsModule.MaxTokensPerPhrase) return AssertionsModule.BeforePh;
                    var x = Wide.Cmp(lexer.WordRawText(phtd1.WordSequence[i]).AsSpan(),
                        lexer.WordRawText(phtd2.WordSequence[i]).AsSpan());
                    if (x > 0) return AssertionsModule.AfterPh;
                    if (x < 0) return AssertionsModule.BeforePh;
                }
            }
        }
        {
            bool possiblySubschema = true, possiblySuperschema = true;
            for (var i = 0; i < phtd1.NoTokens; i++)
            {
                var spec1 = phtd1.TokenSequence[i].ToMatch;
                var spec2 = phtd2.TokenSequence[i].ToMatch;
                if ((phtd1.TokenSequence[i].Construct == AssertionsModule.NewLocalIdtc) &&
                    (phtd2.TokenSequence[i].Construct != AssertionsModule.NewLocalIdtc))
                {
                    possiblySuperschema = false;
                }
                else if ((phtd1.TokenSequence[i].Construct != AssertionsModule.NewLocalIdtc) &&
                    (phtd2.TokenSequence[i].Construct == AssertionsModule.NewLocalIdtc))
                {
                    possiblySubschema = false;
                }
                else
                {
                    var wontMix = 0;
                    var r = Specifications.CompareSpecificity(cm, spec1, spec2, ref wontMix);
                    if (wontMix != 0) { possiblySubschema = false; possiblySuperschema = false; }
                    else if (r < 0) possiblySubschema = false;
                    else if (r > 0) possiblySuperschema = false;
                }
            }
            if (possiblySubschema || possiblySuperschema)
            {
                if ((phtd1.MannerOfReturn != phtd2.MannerOfReturn) ||
                    ((!KindsOps.Eq(phtd1.ReturnKind, phtd2.ReturnKind)) &&
                        KindsBehaviour.Definite(cm.Kinds, phtd1.ReturnKind)))
                    return AssertionsModule.ConflictedPh;
            }
            if (possiblySubschema) return AssertionsModule.SubschemaPh;
            if (possiblySuperschema) return AssertionsModule.SuperschemaPh;
        }
        return AssertionsModule.IncomparablePh;
    }

    public static int InlineTypeDataComparison(CompilerModule cm, IdTypeData? phtd1, IdTypeData? phtd2)
    {
        var l1 = phtd1!.AsInline.OnlyInLoop.Buffer is not null;
        var l2 = phtd2!.AsInline.OnlyInLoop.Buffer is not null;
        if (l1 && !l2) return AssertionsModule.BeforePh;
        if (l2 && !l1) return AssertionsModule.AfterPh;
        return AssertionsModule.EqualPh;
    }

    public static SayDetails? NewSayDetails(CompilerModule cm) => new()
    {
        SayPhrase = AssertionsModule.NotASayPhrase,
        SayPhraseRunningOn = 0,
        SayControlStructure = AssertionsModule.NoSayCs,
        SayPhraseStreamPosition = AssertionsModule.SspNone,
        SayPhraseStreamTokenAt = -1,
        SayPhraseStreamClosingTokenAt = -1,
    };

    public static void MakeSd(CompilerModule cm, SayDetails? sd, int ro, int cs, int pos, int at, int cat)
    {
        sd!.SayPhrase = AssertionsModule.AMiscellaneousSayPhrase;
        if (cm.Assertions.FirstSayMade == 0)
        {
            sd.SayPhrase = AssertionsModule.ThePrimordialSayPhrase;
            cm.Assertions.FirstSayMade = 1;
        }
        sd.SayPhraseRunningOn = ro;
        if (cs >= 0) sd.SayControlStructure = cs;
        if (pos >= 0) sd.SayPhraseStreamPosition = pos;
        if (at >= 0) sd.SayPhraseStreamTokenAt = at;
        if (cat >= 0) sd.SayPhraseStreamClosingTokenAt = cat;
    }

    public static void LogSayDetails(CompilerModule cm, SayDetails? sd)
    {
        var f = cm.Foundation;
        switch (sd!.SayPhrase)
        {
            case AssertionsModule.NotASayPhrase: break;
            case AssertionsModule.AMiscellaneousSayPhrase: f.Log("  A_MISCELLANEOUS_SAY_PHRASE\n"); break;
            case AssertionsModule.ThePrimordialSayPhrase: f.Log("  THE_PRIMORDIAL_SAY_PHRASE\n"); break;
            default: f.Log("  <invalid say phrase status>\n"); break;
        }
        if (sd.SayPhraseRunningOn != 0)
            f.Log("  running on from previous say invocation without implied newline\n");
        switch (sd.SayControlStructure)
        {
            case AssertionsModule.NoSayCs: break;
            case AssertionsModule.IfSayCs: f.Log("  IF_SAY_CS\n"); break;
            case AssertionsModule.EndIfSayCs: f.Log("  END_IF_SAY_CS\n"); break;
            case AssertionsModule.OtherwiseSayCs: f.Log("  OTHERWISE_SAY_CS\n"); break;
            case AssertionsModule.OtherwiseIfSayCs: f.Log("  OTHERWISE_IF_SAY_CS\n"); break;
            default: f.Log("  <invalid say phrase status>\n"); break;
        }
    }

    public static int IsASayPhrase(CompilerModule cm, IdBody? idb)
    {
        if ((idb is not null) && (idb.TypeData.AsSay.SayPhrase != 0)) return 1;
        return 0;
    }

    public static int IsASayXPhrase(CompilerModule cm, IdTypeData? idtd)
    {
        if (idtd!.AsSay.SayPhrase == AssertionsModule.NotASayPhrase) return 0;
        if ((idtd.NoWords == 2) && (idtd.WordSequence[1] < AssertionsModule.MaxTokensPerPhrase))
            return 1;
        return 0;
    }

    public static int IsASpareSayXPhrase(CompilerModule cm, IdTypeData? idtd)
    {
        if (idtd!.AsSay.SayPhrase == AssertionsModule.NotASayPhrase) return 0;
        if ((idtd.NoWords == 2) && (idtd.WordSequence[1] < AssertionsModule.MaxTokensPerPhrase))
        {
            var K = TokenKind(cm, idtd, 0);
            if ((K is not null) && (!KindsBehaviour.Definite(cm.Kinds, K))) return 0;
            return 1;
        }
        return 0;
    }

    public static int IsThePrimordialSay(CompilerModule cm, IdTypeData? idtd)
    {
        if (idtd!.AsSay.SayPhrase == AssertionsModule.ThePrimordialSayPhrase) return 1;
        return 0;
    }

    public static void GetSayData(CompilerModule cm, SayDetails? sd, ref int sayCs, ref int sspTok, ref int sspCtok, ref int sspPos)
    {
        sayCs = sd!.SayControlStructure;
        sspTok = sd.SayPhraseStreamTokenAt;
        sspCtok = sd.SayPhraseStreamClosingTokenAt;
        sspPos = sd.SayPhraseStreamPosition;
    }

    public static int PrefaceForSayHTML(CompilerModule cm, TextStream? OUT, SayDetails? sd, int pasteFormat)
    {
        var f = cm.Foundation;
        if (sd!.SayPhrase != 0)
        {
            if (sd.SayPhrase != AssertionsModule.ThePrimordialSayPhrase)
            {
                switch (pasteFormat)
                {
                    case AssertionsModule.PastePhraseFormat: f.WriteTo(OUT, "["); break;
                    case AssertionsModule.IndexPhraseFormat: f.WriteTo(OUT, "say \"["); break;
                }
            }
            else
            {
                switch (pasteFormat)
                {
                    case AssertionsModule.PastePhraseFormat: f.WriteTo(OUT, "say \"\""); return 2;
                    case AssertionsModule.IndexPhraseFormat: f.WriteTo(OUT, "say \""); break;
                }
            }
            return 1;
        }
        return 0;
    }

    public static void EpilogueForSayHTML(CompilerModule cm, TextStream? OUT, SayDetails? sd, int pasteFormat)
    {
        var f = cm.Foundation;
        if (sd!.SayPhrase != 0)
        {
            if (sd.SayPhrase != AssertionsModule.ThePrimordialSayPhrase)
            {
                if (pasteFormat == AssertionsModule.PastePhraseFormat) f.WriteTo(OUT, "]");
                else if (pasteFormat == AssertionsModule.IndexPhraseFormat) f.WriteTo(OUT, "]\"");
            }
            else
            {
                if (pasteFormat == AssertionsModule.IndexPhraseFormat) f.WriteTo(OUT, "\"");
            }
        }
    }

    public static int SspMatches(CompilerModule cm, IdTypeData? idtd, int sspTok, int listPos, ref Wording W)
    {
        var thisTok = idtd!.AsSay.SayPhraseStreamTokenAt;
        var thisPos = idtd.AsSay.SayPhraseStreamPosition;
        if (thisTok == -1) return 0;
        if (thisPos != listPos) return 0;
        if (!cm.Words.Lexer.CompareWords(sspTok, thisTok)) return 0;
        W = Wordings.TrimFirstWord(idtd.RegistrationText);
        return 1;
    }

    public static InlineDetails? NewInlineDetails(CompilerModule cm) => new()
    {
        InvokedInlineNotAsCall = 0,
        LetPhrase = AssertionsModule.NotALetPhrase,
        BlockFollows = AssertionsModule.NoBlockFollows,
        OnlyInLoop = default,
        AssignmentPhrase = 0,
        OffsetAssignmentPhrase = 0,
        ArithmeticalOperation = -1,
    };

    public static void MakeId(CompilerModule cm, InlineDetails? id, int op, int assgn, int offset, int let, int blk, int onlyIn)
    {
        id!.ArithmeticalOperation = op;
        id.AssignmentPhrase = assgn;
        id.OffsetAssignmentPhrase = offset;
        if ((let == AssertionsModule.AssignmentLetPhrase) && (cm.Assertions.NoLetsMade++ >= 3))
            let = AssertionsModule.NotALetPhrase;
        id.LetPhrase = let;
        id.BlockFollows = blk;
        if (onlyIn == -1) id.OnlyInLoop = LoopText;
        else if (onlyIn > 0) id.OnlyInLoop = cm.Words.Lexer.WordText(onlyIn);
    }

    private static readonly WideText LoopText = WideText.FromString("loop");

    public static void LogInlineDetails(CompilerModule cm, InlineDetails? id)
    {
        var f = cm.Foundation;
        if (id!.BlockFollows != 0) f.Log("  block follows\n");
        if (id.LetPhrase != AssertionsModule.NotALetPhrase) f.Log("  let phrase (%d)\n", id.LetPhrase);
        if (id.OnlyInLoop.Buffer is not null) f.Log("  may only be used in a %w body\n", id.OnlyInLoop);
        switch (id.InvokedInlineNotAsCall)
        {
            case 1: f.Log("  invoked inline\n"); break;
            case 0: f.Log("  invoked by I6 function call\n"); break;
        }
    }

    public static void MakeInline(CompilerModule cm, IdTypeData? idtd)
    {
        if (idtd is null) InternalErrorException.Raise("null idtd", "inform7/assertions-module/Chapter 5/Phrase Type Data.w", 644);
        idtd!.AsInline.InvokedInlineNotAsCall = 1;
    }

    public static int InvokedInline(CompilerModule cm, IdBody? idb)
    {
        if (idb is null) return 0;
        return idb.TypeData.AsInline.InvokedInlineNotAsCall;
    }

    public static int IsALetAssignment(CompilerModule cm, IdBody? idb)
    {
        if (idb is null) return 0;
        if (idb.TypeData.AsInline.LetPhrase == AssertionsModule.AssignmentLetPhrase) return 1;
        return 0;
    }

    public static int IsALetEquation(CompilerModule cm, IdBody? idb)
    {
        if (idb is null) return 0;
        if (idb.TypeData.AsInline.LetPhrase == AssertionsModule.EquationLetPhrase) return 1;
        return 0;
    }

    public static int ArithmeticOperation(CompilerModule cm, IdBody? idb)
    {
        if (idb is null) return -1;
        return idb.TypeData.AsInline.ArithmeticalOperation;
    }

    public static int IsArithmeticPhrase(CompilerModule cm, IdBody? idb)
    {
        switch (ArithmeticOperation(cm, idb))
        {
            case KindsDimensions.PlusOperation:
            case KindsDimensions.MinusOperation:
            case KindsDimensions.TimesOperation:
            case KindsDimensions.DivideOperation:
            case KindsDimensions.RemainderOperation:
            case KindsDimensions.ApproximateOperation:
            case KindsDimensions.RootOperation:
            case KindsDimensions.RealRootOperation:
            case KindsDimensions.CubeRootOperation:
                return 1;
        }
        return 0;
    }

    public static int IsAssignmentPhrase(CompilerModule cm, IdBody? idb)
    {
        if (idb is null) return 0;
        return idb.TypeData.AsInline.AssignmentPhrase;
    }

    public static int IsOffsetAssignmentPhrase(CompilerModule cm, IdBody? idb)
    {
        if (idb is null) return 0;
        return idb.TypeData.AsInline.OffsetAssignmentPhrase;
    }

    public static WideText OnlyIn(CompilerModule cm, IdBody? idb)
    {
        if (idb is not null) return idb.TypeData.AsInline.OnlyInLoop;
        return default;
    }

    public static int BlockFollows(CompilerModule cm, IdBody? idb)
    {
        if (idb is null) return 0;
        return idb.TypeData.AsInline.BlockFollows;
    }

    public static int ReturnDecidedDimensionally(CompilerModule cm, IdTypeData? idtd)
    {
        if ((idtd!.MannerOfReturn == AssertionsModule.DecidesValueMor) &&
            (idtd.AsInline.ArithmeticalOperation >= 0)) return 1;
        return 0;
    }

    public static void Log(CompilerModule cm, IdTypeData? idtd)
    {
        var f = cm.Foundation;
        Kind? unused = null;
        f.Log("  IDTD: register as <%W>\n  %s\n", idtd!.RegistrationText,
            DescribeMannerOfReturn(cm, idtd.MannerOfReturn, idtd, ref unused));
        if (idtd.MannerOfReturn == AssertionsModule.DecidesValueMor)
            f.Log("  decides value of kind %u\n", idtd.ReturnKind);
        f.Log("  ");
        for (var i = 0; i < idtd.NoWords; i++)
            if (idtd.WordSequence[i] < AssertionsModule.MaxTokensPerPhrase)
                f.Log("#%d ", idtd.WordSequence[i]);
            else
                f.Log("%N ", idtd.WordSequence[i]);
        f.Log("(%d words)\n", idtd.NoWords);
        for (var i = 0; i < idtd.NoTokens; i++)
            f.Log("  #%d: \"%W\" = $P\n", i,
                idtd.TokenSequence[i].TokenName, idtd.TokenSequence[i].ToMatch);
        LogInlineDetails(cm, idtd.AsInline);
        LogSayDetails(cm, idtd.AsSay);
    }

    public static void LogBriefly(CompilerModule cm, IdTypeData? idtd)
    {
        var f = cm.Foundation;
        if (idtd is null) { f.Log("<null-IDTD>"); return; }
        f.Log("\"%W\"", idtd.RegistrationText);
        switch (idtd.MannerOfReturn)
        {
            case AssertionsModule.DecidesConditionMor: f.Log("(=condition)"); break;
            case AssertionsModule.DecidesValueMor: f.Log("(=%u)", idtd.ReturnKind); break;
        }
    }

    public static void WriteHTMLRepresentation(CompilerModule cm, TextStream? OUT, IdTypeData? idtd, int pasteFormat, ParseNode? inv)
    {
        var f = cm.Foundation;
        var html = f.Html;
        int seqFrom = 0, seqTo = idtd!.NoWords;

        var writingASay = PrefaceForSayHTML(cm, OUT, idtd.AsSay, pasteFormat);
        if (writingASay == 2) return;
        if (writingASay != 0) seqFrom = 1;

        if (idtd.AsInline.BlockFollows != 0) seqTo--;

        if ((pasteFormat == AssertionsModule.PastePhraseFormat) && (writingASay == 0))
        {
            if (idtd.WordSequence[0] < AssertionsModule.MaxTokensPerPhrase) seqFrom++;
            if ((idtd.WordSequence[seqTo - 1] < AssertionsModule.MaxTokensPerPhrase) &&
                (idtd.AsInline.BlockFollows == AssertionsModule.NoBlockFollows)) seqTo--;
        }
        for (var j = seqFrom; j < seqTo; j++)
        {
            if (j > seqFrom) f.WriteTo(OUT, " ");
            var ix = idtd.WordSequence[j];
            if (ix < AssertionsModule.MaxTokensPerPhrase)
            {
                switch (pasteFormat)
                {
                    case AssertionsModule.IndexPhraseFormat:
                        if (writingASay == 0) f.WriteTo(OUT, "(");
                        if (inv is not null)
                        {
                            var found = Invocations.GetTokenAsParsed(cm, inv, ix);
                            if (Node.Is(found, NodeType.UnknownNt))
                                html.BeginSpan(OUT, Str.Literal("indexdullred"));
                            else
                                html.BeginSpan(OUT, Str.Literal("indexdullgreen"));
                            f.WriteTo(OUT, "%W", Node.GetText(found));
                            html.EndSpan(OUT);
                            f.WriteTo(OUT, " - ");
                            Dash.NoteInvTokenText(cm, found,
                                (idtd.TokenSequence[ix].Construct == AssertionsModule.NewLocalIdtc) ? 1 : 0);
                        }
                        WriteTokenConstruct(cm, OUT, idtd, ix);
                        if (writingASay == 0) f.WriteTo(OUT, ")");
                        break;
                    case AssertionsModule.PastePhraseFormat:
                        f.WriteTo(OUT, "...");
                        break;
                }
            }
            else
            {
                var p = cm.Words.Lexer.WordRawText(idtd.WordSequence[j]);
                var buf = p.Buffer!;
                var tinted = false;
                for (var i = p.Offset; buf[i] != 0; i++)
                {
                    if ((buf[i] == '/') && (!tinted))
                    {
                        tinted = true;
                        if (pasteFormat == AssertionsModule.PastePhraseFormat) break;
                        html.BeginSpan(OUT, Str.Literal("phraseword"));
                    }
                    f.WriteTo(OUT, "%c", buf[i]);
                }
                if ((pasteFormat != AssertionsModule.PastePhraseFormat) && tinted) html.EndSpan(OUT);
            }
        }
        if (idtd.AsInline.BlockFollows != 0)
        {
            if (pasteFormat != 0) f.WriteTo(OUT, ":\n");
            else
            {
                f.WriteTo(OUT, ":");
                html.TagPlain(OUT, "br");
                f.WriteTo(OUT, "&nbsp;&nbsp;&nbsp;");
                html.OpenTag(OUT, "i");
                html.BeginSpan(OUT, Str.Literal("phrasetokenvaluetext"));
                f.WriteTo(OUT, "phrases");
                html.EndSpan(OUT);
                html.Close(OUT, "i");
            }
        }

        EpilogueForSayHTML(cm, OUT, idtd.AsSay, pasteFormat);
    }

    private static void WriteTokenConstruct(CompilerModule cm, TextStream? OUT, IdTypeData idtd, int ix)
    {
        var f = cm.Foundation;
        var html = f.Html;
        switch (idtd.TokenSequence[ix].Construct)
        {
            case AssertionsModule.StandardIdtc:
                {
                    var spec = idtd.TokenSequence[ix].ToMatch;
                    if (Specifications.IsKindLike(cm, spec) != 0)
                    {
                        html.BeginSpan(OUT, Str.Literal("phrasetokendesctext"));
                        KindsTextual.Write(cm.Kinds, OUT, idtd.TokenSequence[ix].TokenKind);
                        html.EndSpan(OUT);
                    }
                    else if (Node.Is(spec, (uint)CoreModule.ConstantNt) ||
                        (Specifications.IsDescription(cm, spec) != 0))
                    {
                        html.BeginSpan(OUT, Str.Literal("phrasetokendesctext"));
                        f.WriteTo(OUT, "%W", Node.GetText(spec));
                        html.EndSpan(OUT);
                    }
                    else
                    {
                        html.OpenTag(OUT, "i");
                        html.BeginSpan(OUT, Str.Literal("phrasetokenvaluetext"));
                        Specifications.WriteOutInEnglish(cm, OUT, spec);
                        html.EndSpan(OUT);
                        html.Close(OUT, "i");
                    }
                    break;
                }
            case AssertionsModule.NewLocalIdtc:
                html.BeginSpan(OUT, Str.Literal("phrasetokentext"));
                f.WriteTo(OUT, "a new name");
                html.EndSpan(OUT); break;
            case AssertionsModule.OldLocalIdtc:
                html.BeginSpan(OUT, Str.Literal("phrasetokentext"));
                f.WriteTo(OUT, "a temporary named value");
                if ((TokenKind(cm, idtd, ix) is not null) &&
                    (!KindsOps.Eq(TokenKind(cm, idtd, ix), cm.Kinds.KValue)))
                {
                    f.WriteTo(OUT, " holding ");
                    KindsTextual.WriteArticled(cm.Kinds, OUT, TokenKind(cm, idtd, ix));
                }
                html.EndSpan(OUT); break;
            case AssertionsModule.ConditionIdtc:
                html.BeginSpan(OUT, Str.Literal("phrasetokentext"));
                f.WriteTo(OUT, "a condition");
                html.EndSpan(OUT); break;
            case AssertionsModule.StorageIdtc:
                html.BeginSpan(OUT, Str.Literal("phrasetokentext"));
                f.WriteTo(OUT, "a stored value");
                html.EndSpan(OUT); break;
            case AssertionsModule.TableRefIdtc:
                html.BeginSpan(OUT, Str.Literal("phrasetokentext"));
                f.WriteTo(OUT, "a table entry");
                html.EndSpan(OUT); break;
            case AssertionsModule.KindNameIdtc:
                html.BeginSpan(OUT, Str.Literal("phrasetokentext"));
                f.WriteTo(OUT, "name of kind");
                html.EndSpan(OUT); break;
            case AssertionsModule.VoidIdtc:
                html.BeginSpan(OUT, Str.Literal("phrasetokentext"));
                f.WriteTo(OUT, "a phrase");
                html.EndSpan(OUT); break;
        }
    }

    public static void InvWriteHTMLRepresentation(CompilerModule cm, TextStream? OUT, ParseNode? inv)
    {
        var f = cm.Foundation;
        var idb = AssertionsNodeAnnotations.PhraseInvoked.Get(inv);
        if (idb is not null)
        {
            var idtd = idb.TypeData;
            if (Wordings.Nonempty(ToPhraseFamily.DocRef(cm, idb.HeadOfDefn)))
            {
                var pds = Str.New();
                f.WriteTo(pds, "%+W",
                    Wordings.OneWord(Wordings.FirstWn(ToPhraseFamily.DocRef(cm, idb.HeadOfDefn))));
                cm.Html.DocReferences.LinkTo(OUT, pds, -1);
            }
            else
                LinkToWord(cm, OUT, Wordings.FirstWn(Node.GetText(ImperativeDefinitions.BodyAt(cm, idb))));
            f.WriteTo(OUT, " ");
            WriteHTMLRepresentation(cm, OUT, idtd, AssertionsModule.IndexPhraseFormat, inv);
            f.WriteTo(OUT, " ");
            switch (Dash.ReadingPassed(cm, inv))
            {
                case 1: f.Html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/tick.png"); break;
                case 0: f.Html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/cross.png"); break;
                default: f.Html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/greytick.png"); break;
            }
        }
    }

    /// <summary>
    /// Upstream's <c>IndexUtilities::link_to(OUT, wn, FALSE)</c>, as the index module
    /// carries it out inside <c>inform7</c>: a link to the source text of a word.
    /// </summary>
    private static void LinkToWord(CompilerModule cm, TextStream? OUT, int wn)
    {
        var sl = cm.Words.Lexer.WordLocation(wn);
        var E = cm.Index.ExtensionOfSource?.Invoke(sl.FileOfOrigin);
        if (E is not null)
        {
            if (E.IsStandard == false)
            {
                cm.Foundation.WriteTo(OUT, " ");
                E.BeginLink(OUT);
                cm.Foundation.Html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/Revealext.png");
                E.EndLink(OUT);
            }
            return;
        }
        cm.Html.SourceLinks.Link(OUT, sl, false);
    }
}
