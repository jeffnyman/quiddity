// Ported from Inform 7, assertions module: Chapter 5/Parsing Type Data.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsOps = Quiddity.Kinds.Kinds;
using Pb = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int DecRann = 1; // DEC_RANN
    public const int DevRann = 2; // DEV_RANN
    public const int TocRann = 3; // TOC_RANN
    public const int TovRann = 4; // TOV_RANN
    public const int ToRann = 5; // TO_RANN
    public const int NoAnn = 0; // NO_ANN
    public const int SayAnn = 1; // SAY_ANN
    public const int LetAnn = 2; // LET_ANN
    public const int BlockAnn = 3; // BLOCK_ANN
    public const int InLoopAnn = 4; // IN_LOOP_ANN
    public const int InAnn = 5; // IN_ANN
    public const int ConditionalAnn = 6; // CONDITIONAL_ANN
    public const int LoopAnn = 7; // LOOP_ANN
    public const int NoSann = 1; // NO_SANN
    public const int ControlSann = 2; // CONTROL_SANN
    public const int BeginSann = 3; // BEGIN_SANN
    public const int ContinueSann = 4; // CONTINUE_SANN
    public const int EndmSann = 5; // ENDM_SANN
    public const int EndSann = 6; // END_SANN

    public int NoTruthStateDecisionsAllowed; // no_truth_state_decisions_allowed
}

public sealed partial class AssertionsNonterminals
{
    // Upstream's Preform variables for the phrase preamble grammar.
    public int DeprecatedVal; // deprecated_NTMV
    public int SayAnnVal; // say_ann_NTMV
    public int OperationVal; // operation_NTMV
    public int AssignVal; // assign_NTMV
    public int OffsetVal; // offset_NTMV
    public int EqnVal; // eqn_NTMV
    public int RunOnVal; // run_on_NTMV
    public int ControlVal; // control_NTMV
    public int TokenConstructVal; // token_construct_NTMV

    private int ToReturnDataC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = AssertionsModule.DecRann; xp = null; break;
            case 1: x = AssertionsModule.DevRann; xp = null; break;
            case 2: x = AssertionsModule.TocRann; xp = null; break;
            case 3: x = AssertionsModule.TocRann; xp = null; break;
            case 4: x = AssertionsModule.TovRann; xp = rp[1]; break;
            case 5: x = AssertionsModule.TovRann; xp = rp[1]; break;
            case 6: x = AssertionsModule.ToRann; xp = null; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ReturnKindC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1:
                Pb.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                Pb.QuoteWording(cm.Problems, 2, w);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), ParsingIDTypeData.P("PM_UnknownValueToDecide", 114));
                Pb.IssueProblemSegment(cm.Problems,
                    "The phrase you describe in %1 seems to be trying to decide a value, " +
                    "but '%2' is not a kind that I recognise. (I had expected something " +
                    "like 'number' or 'object' - see the Kinds index for what's available.)");
                Pb.IssueProblemEnd(cm.Problems);
                xp = cm.Kinds.KNumber;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int PhrasePreambleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; DeprecatedVal = 1; break;
            case 1: x = AssertionsModule.SayAnn; SayAnnVal = r[1]; break;
            case 2: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ToPreambleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; OperationVal = r[2]; break;
            case 1: x = r[1]; AssignVal = 1; break;
            case 2: x = r[1]; OffsetVal = 1; AssignVal = 1; break;
            case 3: x = AssertionsModule.LetAnn; EqnVal = 1; break;
            case 4: x = AssertionsModule.LetAnn; EqnVal = 0; break;
            case 5: x = AssertionsModule.BlockAnn; break;
            case 6: x = AssertionsModule.ConditionalAnn; break;
            case 7: x = AssertionsModule.LoopAnn; break;
            case 8: x = AssertionsModule.InLoopAnn; break;
            case 9: x = AssertionsModule.InAnn; break;
            case 10: x = AssertionsModule.NoAnn; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SayPreambleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; RunOnVal = 1; break;
            case 1: x = AssertionsModule.ControlSann; ControlVal = AssertionsModule.OtherwiseSayCs; break;
            case 2: x = AssertionsModule.ControlSann; ControlVal = AssertionsModule.OtherwiseIfSayCs; break;
            case 3: x = AssertionsModule.ControlSann; ControlVal = AssertionsModule.IfSayCs; break;
            case 4: x = AssertionsModule.ControlSann; ControlVal = AssertionsModule.EndIfSayCs; break;
            case 5: x = AssertionsModule.BeginSann; break;
            case 6: x = AssertionsModule.ContinueSann; break;
            case 7: x = AssertionsModule.EndmSann; break;
            case 8: x = AssertionsModule.EndSann; break;
            case 9: x = AssertionsModule.NoSann; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int PhraseVettingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                {
                    var RW = PhraseVetting.GetRW(2);
                    var prep = (Preposition?)rp[2];
                    Pb.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                    if (Prepositions.GetWherePuCreated(prep!) is null)
                        Pb.QuoteText(cm.Problems, 4, "This is a relation defined inside Inform.");
                    else
                        Pb.QuoteSource(cm.Problems, 4, Prepositions.GetWherePuCreated(prep!));
                    Pb.QuoteWording(cm.Problems, 2, w);
                    Pb.QuoteWording(cm.Problems, 3, RW);
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), ParsingIDTypeData.P("PM_MasksRelation", 297));
                    Pb.IssueProblemSegment(cm.Problems,
                        "I don't want you to define a phrase with the wording you've used in " +
                        "in %1 because it could be misunderstood. There is already a definition " +
                        "of what it means for something to be '%3' something else, so this " +
                        "phrase definition would look too much like testing whether " +
                        "'X is %3 Y'. (%4.)");
                    Pb.IssueProblemEnd(cm.Problems);
                    xp = cm.Kinds.KNumber;
                    break;
                }
            default: x = r[0]; break;
        }
        return 1;
    }

    private int PhraseDefinitionWordOrTokenC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), ParsingIDTypeData.P("PM_TokenWithEmptyBrackets", 545),
                    "nothing is between the opening bracket '(' and its matching close bracket ')'",
                    "so I can't see what is meant to be the fixed text and what is meant to be " +
                    "changeable. The idea is to put brackets around whatever varies from one " +
                    "usage to another: for instance, 'To contribute (N - a number) dollars: ...'.");
                x = 2;
                break;
            case 1: x = 1; xp = rp[1]; TokenConstructVal = r[1]; break;
            case 2:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), ParsingIDTypeData.P("PM_TokenWithoutCloseBracket", 553),
                    "the opening bracket '(' has no matching close bracket ')'",
                    "so I can't see what is meant to be the fixed text and what is meant to be " +
                    "changeable. The idea is to put brackets around whatever varies from one " +
                    "usage to another: for instance, 'To contribute (N - a number) dollars: ...'.");
                x = 2;
                break;
            case 3:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), ParsingIDTypeData.P("PM_TokenWithoutOpenBracket", 561),
                    "a close bracket ')' appears here with no matching open '('",
                    "so I can't see what is meant to be the fixed text and what is meant to be " +
                    "changeable. The idea is to put brackets around whatever varies from one usage " +
                    "to another: for instance, 'To contribute (N - a number) dollars: ...'.");
                x = 2;
                break;
            case 4: x = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int PhraseTokenDeclarationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var KValue = cm.Kinds.KValue;
        switch (r[0])
        {
            case 0:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), ParsingIDTypeData.P("PM_TokenWithNestedBrackets", 624),
                    "the name of the token inside the brackets '(' and ')' and before the hyphen '-' " +
                    "itself contains another open bracket '('",
                    "which is not allowed.");
                x = AssertionsModule.ErroneousIdtc; xp = null;
                break;
            case 1: x = AssertionsModule.NewLocalIdtc; xp = Specifications.FromKind(cm, KValue); break;
            case 2: x = AssertionsModule.NewLocalIdtc; xp = Specifications.FromKind(cm, (Kind?)rp[1]); break;
            case 3: x = AssertionsModule.NewLocalIdtc; xp = Specifications.FromKind(cm, (Kind?)rp[1]); break;
            case 4: x = AssertionsModule.NewLocalIdtc; xp = Specifications.FromKind(cm, KValue); break;
            case 5: x = AssertionsModule.NewLocalIdtc; xp = Specifications.FromKind(cm, (Kind?)rp[1]); break;
            case 6: x = AssertionsModule.NewLocalIdtc; xp = Specifications.FromKind(cm, (Kind?)rp[1]); break;
            case 7: x = AssertionsModule.OldLocalIdtc; xp = ParsingIDTypeData.Match(cm, KValue, PhraseTokenDeclaration.GetRW(2)); break;
            case 8: x = AssertionsModule.OldLocalIdtc; xp = ParsingIDTypeData.Match(cm, (Kind?)rp[1], PhraseTokenDeclaration.GetRW(2)); break;
            case 9: x = AssertionsModule.OldLocalIdtc; xp = ParsingIDTypeData.Match(cm, (Kind?)rp[1], PhraseTokenDeclaration.GetRW(2)); break;
            case 10: x = AssertionsModule.OldLocalIdtc; xp = ParsingIDTypeData.Match(cm, KValue, PhraseTokenDeclaration.GetRW(2)); break;
            case 11: x = AssertionsModule.OldLocalIdtc; xp = ParsingIDTypeData.Match(cm, (Kind?)rp[1], PhraseTokenDeclaration.GetRW(2)); break;
            case 12: x = AssertionsModule.OldLocalIdtc; xp = ParsingIDTypeData.Match(cm, (Kind?)rp[1], PhraseTokenDeclaration.GetRW(2)); break;
            case 13: x = AssertionsModule.ConditionIdtc; xp = null; break;
            case 14: x = AssertionsModule.ConditionIdtc; xp = null; break;
            case 15: x = AssertionsModule.VoidIdtc; xp = null; break;
            case 16: x = AssertionsModule.VoidIdtc; xp = null; break;
            case 17: x = AssertionsModule.StorageIdtc; xp = ParsingIDTypeData.Match(cm, KValue, PhraseTokenDeclaration.GetRW(2)); break;
            case 18: x = AssertionsModule.StorageIdtc; xp = ParsingIDTypeData.Match(cm, (Kind?)rp[1], PhraseTokenDeclaration.GetRW(2)); break;
            case 19: x = AssertionsModule.TableRefIdtc; xp = ParsingIDTypeData.Match(cm, KValue, PhraseTokenDeclaration.GetRW(2)); break;
            case 20: x = AssertionsModule.TableRefIdtc; xp = ParsingIDTypeData.Match(cm, KValue, PhraseTokenDeclaration.GetRW(2)); break;
            case 21: x = AssertionsModule.StandardIdtc; xp = rp[1]; break;
            case 22: x = AssertionsModule.KindNameIdtc; xp = rp[1]; break;
            case 23:
                Pb.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                Pb.QuoteWording(cm.Problems, 2, PhraseTokenDeclaration.GetRW(2));
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), ParsingIDTypeData.P("PM_BadTypeIndication", 633));
                Pb.IssueProblemSegment(cm.Problems,
                    "In %1, the text '%2' after the hyphen should tell me what kind of value goes here " +
                    "(like 'a number', or 'a vehicle'), but it's not something I recognise.");
                Pb.IssueProblemEnd(cm.Problems);
                x = AssertionsModule.ErroneousIdtc; xp = null;
                break;
            case 24: x = -AssertionsModule.KindNameIdtc; xp = rp[1]; break;
            case 25:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), ParsingIDTypeData.P("PM_TokenMisunderstood", 641),
                    "the brackets '(' and ')' here neither say that something varies but has a given " +
                    "type, nor specify a called name",
                    "so I can't make sense of them. For a 'To...' phrase, brackets like this are used " +
                    "with a hyphen dividing the name for a varying value and the kind it has: for " +
                    "instance, 'To contribute (N - a number) dollars: ...'. Rules, on the other hand, " +
                    "use brackets to give names to things or rooms found when matching conditions: " +
                    "for instance, 'Instead of opening a container in the presence of a man (called " +
                    "the box-watcher): ...'");
                x = AssertionsModule.ErroneousIdtc; xp = null;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SKindAsNameTokenR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var s = cm.Kinds.KindParsingMode;
        cm.Kinds.KindParsingMode = KindsTextual.PhraseTokenKindParsing;
        var t = cm.Words.Preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKindAsNameToken, w);
        cm.Kinds.KindParsingMode = s;
        if (t != 0)
        {
            x = 1; xp = ParsingIDTypeData.Match(cm, (Kind?)cm.Words.Nonterminals.MostRecentResultP, w);
            return 1;
        }
        return 0;
    }
}

public static partial class ParsingIDTypeData
{
    private const string SourceFile = "inform7/assertions-module/Chapter 5/Parsing Type Data.w";

    internal static Sigil P(string name, int line) => new(name, SourceFile, line);

    public static void Parse(CompilerModule cm, IdTypeData? idtd, Wording XW)
    {
        var sayFlag = 0;

        if (Wordings.Nonempty(XW))
            XW = PhtdParseReturnData(cm, idtd, XW);
        if (Wordings.Nonempty(XW))
            cm.Html.DocReferences.PositionOfSymbol(ref XW);
        if (Wordings.Nonempty(XW))
            XW = PhtdParseDoodads(cm, idtd, XW, ref sayFlag);

        var OW = Wordings.EmptyWording;
        var cw = -1;
        {
            var bl = 0;
            var lexer = cm.Words.Lexer;
            var v = cm.Words.Vocabulary;
            if (Wordings.Nonempty(XW))
                for (var i = Wordings.FirstWn(XW); i <= Wordings.LastWn(XW); i++)
                {
                    if ((lexer.Word(i) == v.OpenBraceV) || (lexer.Word(i) == v.OpenBracketV)) bl++;
                    if ((lexer.Word(i) == v.CloseBraceV) || (lexer.Word(i) == v.CloseBracketV)) bl--;
                    if ((lexer.Word(i) == v.CommaV) && (bl == 0) &&
                        (i > Wordings.FirstWn(XW)) && (i < Wordings.LastWn(XW))) { cw = i; break; }
                }
        }
        if (cw >= 0)
        {
            var commaPresagesOptions = true;
            if ((cm.Words.Preform.ParseNtAgainstWordRange(cm.Supervisor.Nonterminals.ControlStructurePhrase, XW) != 0) &&
                ControlStructures.CommaPossible(cm.Supervisor, (ControlStructurePhrase?)cm.Words.Nonterminals.MostRecentResultP))
                commaPresagesOptions = false;
            if (commaPresagesOptions)
            {
                if (sayFlag != 0)
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_SayWithPhraseOptions", 72),
                        "phrase options are not allowed for 'say' phrases",
                        "because the commas would lead to ambiguous sentences, and because the content of a " +
                        "substitution is intended to be something conceptually simple and not needing " +
                        "clarification.");
                OW = Wordings.From(XW, cw + 1);
                XW = Wordings.UpTo(XW, cw - 1);
            }
        }
        idtd!.RegistrationText = XW;
        PhtdMainPrototype(cm, idtd);
        PhraseOptions.ParseDeclaredOptions(cm, idtd.OptionsData, OW);
    }

    public static Wording PhtdParseReturnData(CompilerModule cm, IdTypeData? idtd, Wording XW)
    {
        idtd!.ReturnKind = null;
        var nt = cm.Assertions.Nonterminals.ToReturnData;
        if (cm.Words.Preform.ParseNtAgainstWordRange(nt, XW) != 0)
        {
            XW = nt.GetRW(1);
            var mor = -1;
            Kind? K = null;
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case AssertionsModule.DecRann: break;
                case AssertionsModule.DevRann: break;
                case AssertionsModule.TocRann: mor = AssertionsModule.DecidesConditionMor; break;
                case AssertionsModule.TovRann: mor = AssertionsModule.DecidesValueMor; K = (Kind?)cm.Words.Nonterminals.MostRecentResultP; break;
                case AssertionsModule.ToRann: mor = AssertionsModule.DecidesNothingMor; break;
            }
            if (mor >= 0) IDTypeData.SetMor(cm, idtd, mor, K);
        }
        else
        {
            cm.Foundation.WriteTo(cm.Foundation.StdErr, "XW = %W\n", XW);
            InternalErrorException.Raise("to phrase without to", "inform7/assertions-module/Chapter 5/Parsing Type Data.w", 143);
        }
        if (KindsOps.Eq(idtd.ReturnKind, cm.Kinds.KTruthState))
        {
            if (cm.Assertions.NoTruthStateDecisionsAllowed++ > 0)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_TruthStateToDecide", 148),
                    "phrases are not allowed to decide a truth state",
                    "and should be defined with the form 'To decide if ...' rather than " +
                    "'To decide what truth state is ...'.");
            }
        }
        return XW;
    }

    public static Wording PhtdParseDoodads(CompilerModule cm, IdTypeData? idtd, Wording W, ref int sayFlag)
    {
        var nts = cm.Assertions.Nonterminals;
        nts.OperationVal = -1; nts.AssignVal = 0; nts.OffsetVal = 0;
        nts.DeprecatedVal = 0; nts.RunOnVal = 0;
        cm.Words.Preform.ParseNtAgainstWordRange(nts.PhrasePreamble, W);
        if (cm.Words.Nonterminals.MostRecentResult == AssertionsModule.SayAnn) W = nts.SayPreamble.GetRW(1);
        else W = nts.ToPreamble.GetRW(1);

        if (nts.DeprecatedVal != 0) IDTypeData.DeprecatePhrase(cm, idtd);

        int let = 0, blk = AssertionsModule.NoBlockFollows, onlyIn = 0;
        switch (cm.Words.Nonterminals.MostRecentResult)
        {
            case AssertionsModule.BlockAnn: blk = AssertionsModule.MiscellaneousBlockFollows; break;
            case AssertionsModule.ConditionalAnn: blk = AssertionsModule.ConditionalBlockFollows; break;
            case AssertionsModule.InAnn:
                {
                    var OW = nts.ToPreamble.GetRW(2);
                    onlyIn = Wordings.FirstWn(OW);
                    break;
                }
            case AssertionsModule.InLoopAnn: onlyIn = -1; break;
            case AssertionsModule.LetAnn:
                if (nts.EqnVal != 0) let = AssertionsModule.EquationLetPhrase;
                else let = AssertionsModule.AssignmentLetPhrase;
                break;
            case AssertionsModule.LoopAnn: blk = AssertionsModule.LoopBodyBlockFollows; break;
            case AssertionsModule.SayAnn:
                {
                    sayFlag = 1;
                    int cs = -1, pos = -1, at = -1, cat = -1;
                    Wording XW;
                    switch (nts.SayAnnVal)
                    {
                        case AssertionsModule.ControlSann: cs = nts.ControlVal; break;
                        case AssertionsModule.BeginSann:
                            pos = AssertionsModule.SspStart; XW = nts.SayPreamble.GetRW(2);
                            at = Wordings.FirstWn(XW); break;
                        case AssertionsModule.ContinueSann:
                            pos = AssertionsModule.SspMiddle; XW = nts.SayPreamble.GetRW(2);
                            at = Wordings.FirstWn(XW); break;
                        case AssertionsModule.EndmSann:
                            pos = AssertionsModule.SspEnd; XW = nts.SayPreamble.GetRW(2);
                            at = Wordings.FirstWn(XW);
                            XW = nts.SayPreamble.GetRW(3); cat = Wordings.FirstWn(XW);
                            break;
                        case AssertionsModule.EndSann:
                            pos = AssertionsModule.SspEnd; XW = nts.SayPreamble.GetRW(2);
                            at = Wordings.FirstWn(XW); break;
                    }
                    IDTypeData.MakeSd(cm, idtd!.AsSay, nts.RunOnVal, cs, pos, at, cat);
                    break;
                }
        }
        IDTypeData.MakeId(cm, idtd!.AsInline, nts.OperationVal, nts.AssignVal, nts.OffsetVal,
            let, blk, onlyIn);

        cm.Words.Preform.ParseNtAgainstWordRange(nts.PhraseVetting, W);
        return W;
    }

    public static void PhtdMainPrototype(CompilerModule cm, IdTypeData? idtd)
    {
        var nts = cm.Assertions.Nonterminals;
        idtd!.NoTokens = 0;
        idtd.NoWords = 0;

        var W = idtd.RegistrationText;
        var i = Wordings.FirstWn(W);
        while (i <= Wordings.LastWn(W))
        {
            var wordToAdd = 0;
            cm.Words.Preform.ParseNtAgainstWordRange(nts.PhraseDefinitionWordOrToken, Wordings.From(W, i));
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case 2: return;
                case 1:
                    {
                        int C = nts.TokenConstructVal, nameSupplied = 1;
                        if (C < 0) { C = -C; nameSupplied = 0; }
                        if (C == AssertionsModule.ErroneousIdtc) return;

                        var spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;

                        var TW = Wordings.EmptyWording;
                        if (nameSupplied != 0) TW = nts.PhraseTokenDeclaration.GetRW(1);

                        var A = nts.PhraseDefinitionWordOrToken.GetRW(1);
                        i = Wordings.FirstWn(A);
                        W = Wordings.UpTo(W, Wordings.LastWn(A));

                        if ((C != AssertionsModule.StandardIdtc) &&
                            (C != AssertionsModule.KindNameIdtc) &&
                            (idtd.AsInline.InvokedInlineNotAsCall == 0))
                        {
                            Pb.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                            Pb.QuoteWording(cm.Problems, 2, Node.GetText(spec));
                            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_NoninlineUsesNonvalues", 395));
                            Pb.IssueProblemSegment(cm.Problems,
                                "In %1, the text '%2' after the hyphen should tell me what kind of " +
                                "value goes here (like 'a number', or 'a vehicle'), but this is not " +
                                "a kind: it does describe something I can understand, but not " +
                                "something which can then be used as a value. (It would be allowed " +
                                "in low-level, so-called 'inline' phrase definitions, but not in a " +
                                "standard phrase definition like this one.)");
                            Pb.IssueProblemEnd(cm.Problems);
                            return;
                        }

                        if (Specifications.IsDescription(cm, spec) != 0)
                        {
                            var prop = Descriptions.ToProposition(cm, spec);
                            if (Binding.NumberFree(cm.Calculus, prop) != 1)
                            {
                                cm.Foundation.Log("Spec is: $T\nProposition is: $D\n", spec, prop);
                                Pb.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                                Pb.QuoteWording(cm.Problems, 2, Node.GetText(spec));
                                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_PhraseTokenQuantified", 415));
                                Pb.IssueProblemSegment(cm.Problems,
                                    "In %1, the text '%2' after the hyphen should tell me what kind of " +
                                    "value goes here (like 'a number', or 'a vehicle'), but it has to " +
                                    "be a single value, and not a description of what might be multiple " +
                                    "values. So 'N - a number' is fine, but not 'N - three numbers' or " +
                                    "'N - every number'.");
                                Pb.IssueProblemEnd(cm.Problems);
                                return;
                            }
                        }
                        else if (Node.Is(spec, (uint)CoreModule.TestValueNt)) spec = spec!.Down;

                        {
                            var pht = new IdTypeToken();
                            IDTypeData.SetSpec(cm, pht, spec);
                            pht.Construct = C;
                            pht.TokenName = TW;
                            wordToAdd = idtd.NoTokens;
                            if (idtd.NoTokens >= AssertionsModule.MaxTokensPerPhrase)
                            {
                                if (idtd.NoTokens == AssertionsModule.MaxTokensPerPhrase)
                                {
                                    Pb.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                                    Pb.QuoteWording(cm.Problems, 2, Node.GetText(spec));
                                    Pb.QuoteNumber(cm.Problems, 3, AssertionsModule.MaxTokensPerPhrase);
                                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_TooManyTokens", 376));
                                    Pb.IssueProblemSegment(cm.Problems,
                                        "In %1, I ran out of tokens when I got up to '%2'. " +
                                        "Phrases are only allowed %3 tokens, that is, they " +
                                        "are only allowed %3 bracketed parts in their definitions.");
                                    Pb.IssueProblemEnd(cm.Problems);
                                }
                            }
                            else
                            {
                                idtd.TokenSequence[idtd.NoTokens] = pht;
                                idtd.NoTokens++;
                            }
                        }
                        break;
                    }
                case 0:
                    wordToAdd = i++;
                    break;
            }
            if (idtd.NoWords >= AssertionsModule.MaxWordsPerPhrase)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_PhraseTooLong", 330),
                    "this phrase has too many words",
                    "and needs to be simplified.");
                idtd.RegistrationText = Wordings.UpTo(W, i - 1);
                return;
            }
            idtd.WordSequence[idtd.NoWords++] = wordToAdd;
        }

        {
            int t = 0;
            var declarations = new Kind?[27];
            var usages = new int[27];
            int k;
            for (k = 0; k < idtd.NoTokens; k++)
                t += FindKindVariableDomains(cm, IDTypeData.TokenKind(cm, idtd, k), usages, declarations);
            if (t > 0)
            {
                var problemThrown = false;
                for (var v = 1; (v <= 26) && (!problemThrown); v++)
                    if ((usages[v] > 0) && (declarations[v] is null))
                    {
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_UndeclaredKindVariable", 447),
                            "this phrase uses a kind variable which is not declared",
                            "which is not allowed.");
                        // Upstream uses the variable left over from the tokens loop, which is
                        // then the number of tokens.
                        if (k < AssertionsModule.MaxTokensPerPhrase)
                            IDTypeData.SetSpec(cm, idtd.TokenSequence[k],
                                Descriptions.FromKind(cm, KindsOps.BinaryCon(cm.Kinds, cm.Kinds.ConPhrase!,
                                    cm.Kinds.KValue, cm.Kinds.KValue), 0));
                        problemThrown = true;
                    }
                if (!problemThrown)
                    for (k = 0; k < idtd.NoTokens; k++)
                        if (IDTypeData.TokenKind(cm, idtd, k) is not null)
                            IDTypeData.SubstituteSpec(cm, idtd, k, declarations);
            }
        }
    }

    public static int FindKindVariableDomains(CompilerModule cm, Kind? K, int[] usages, Kind?[] declarations)
    {
        var t = 0;
        if (K is not null)
        {
            var N = KindsOps.GetVariableNumber(cm.Kinds, K);
            if (N > 0)
            {
                t++;
                usages[N]++;
                var dec = KindsOps.GetVariableStipulation(cm.Kinds, K);
                if (dec is not null)
                {
                    if (declarations[N] is not null)
                    {
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_DoublyDeclaredKindVariable", 516),
                            "this phrase declares the same kind variable more than once",
                            "and ought to declare each variable once each.");
                    }
                    declarations[N] = dec;
                }
            }
            if (KindsOps.IsProperConstructor(K))
            {
                var a = KindsOps.ArityOfConstructor(K);
                if (a == 1)
                    t += FindKindVariableDomains(cm, KindsOps.UnaryConstructionMaterial(K), usages, declarations);
                else
                {
                    KindsOps.BinaryConstructionMaterial(K, out var X, out var Y);
                    t += FindKindVariableDomains(cm, X, usages, declarations);
                    t += FindKindVariableDomains(cm, Y, usages, declarations);
                }
            }
        }
        return t;
    }

    public static ParseNode? Match(CompilerModule cm, Kind? K, Wording W)
    {
        var S = Specifications.FromKind(cm, K);
        Node.SetText(S, W);
        return S;
    }
}
