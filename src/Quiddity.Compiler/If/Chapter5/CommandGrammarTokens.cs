// Ported from Inform 7, if module: Chapter 5/Command Grammar Tokens.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>cg_token</c>.</summary>
public sealed class CgToken : Allocated
{
    public Wording TextOfToken;
    public int GrammarTokenCode;
    public ParseNode? WhatTokenDescribes;
    public BinaryPredicate? TokenRelation;
    public NounFilterToken? NounFilter;
    public CommandGrammar? DefinedBy;
    public int SlashClass;
    public int SlashDashDash;
    public CgToken? NextToken;
}

public sealed partial class IFModule
{
    public const int NamedTokenGtc = 1; // NAMED_TOKEN_GTC
    public const int RelatedGtc = 2; // RELATED_GTC
    public const int StuffGtc = 3; // STUFF_GTC
    public const int AnyStuffGtc = 4; // ANY_STUFF_GTC
    public const int AnyThingsGtc = 5; // ANY_THINGS_GTC
    public const int LiteralGtc = 6; // LITERAL_GTC
    public const int UndeterminedGtc = 0; // UNDETERMINED_GTC
    public const int NounTokenGtc = -1; // NOUN_TOKEN_GTC
    public const int MultiTokenGtc = -2; // MULTI_TOKEN_GTC
    public const int MultiinsideTokenGtc = -3; // MULTIINSIDE_TOKEN_GTC
    public const int MultiheldTokenGtc = -4; // MULTIHELD_TOKEN_GTC
    public const int HeldTokenGtc = -5; // HELD_TOKEN_GTC
    public const int CreatureTokenGtc = -6; // CREATURE_TOKEN_GTC
    public const int TopicTokenGtc = -7; // TOPIC_TOKEN_GTC
    public const int MultiexceptTokenGtc = -8; // MULTIEXCEPT_TOKEN_GTC
}

public sealed partial class IFNonterminals
{
    private static Sigil CgtP(string name, int line) =>
        new(name, "inform7/if-module/Chapter 5/Command Grammar Tokens.w", line);

    private int GrammarTokenBreakingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 2; break; // NOT_APPLICABLE
            case 1: x = 1; break;
            case 2: x = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int GrammarTokenC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var pm = cm.Problems;
        switch (r[0])
        {
            case 0:
                x = IFModule.NamedTokenGtc; xp = ParsingPlugin.RvalueFromCommandGrammar(cm, (CommandGrammar?)rp[1]);
                break;
            case 1: x = IFModule.AnyThingsGtc; xp = Specifications.FromKind(cm, cm.If.KThing); break;
            case 2: x = IFModule.AnyStuffGtc; xp = rp[1]; break;
            case 3: x = IFModule.AnyStuffGtc; xp = Specifications.FromKind(cm, cm.If.KThing); break;
            case 4: x = IFModule.AnyStuffGtc; xp = Specifications.FromKind(cm, cm.If.KPerson); break;
            case 5: x = IFModule.AnyStuffGtc; xp = Specifications.FromKind(cm, cm.If.KPerson); break;
            case 6: x = IFModule.AnyStuffGtc; xp = Specifications.FromKind(cm, cm.If.KRoom); break;
            case 7:
                x = IFModule.RelatedGtc;
                xp = Rvalues.FromBinaryPredicate(cm, BinaryPredicates.GetReversal(cm.Calculus, (BinaryPredicate?)rp[1]));
                break;
            case 8:
                x = IFModule.RelatedGtc; xp = Rvalues.FromBinaryPredicate(cm, (BinaryPredicate?)rp[1]);
                break;
            case 9:
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(pm, 2, w);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), CgtP("PM_GrammarBadRelation", 370));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "The grammar token '%2' in the sentence %1 " +
                    "invites me to understand names of related things, " +
                    "but the relation is not one that I know.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                x = IFModule.RelatedGtc; xp = Rvalues.FromBinaryPredicate(cm, cm.Calculus.REquality);
                break;
            case 10: x = r[1]; xp = rp[1]; break;
            case 11: x = IFModule.StuffGtc; xp = Specifications.FromKind(cm, (Kind?)rp[2]); break;
            case 12: x = IFModule.StuffGtc; xp = rp[1]; break;
            case 13:
                cm.Foundation.Log("$T", cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(pm, 2, w);
                CoreProblems.QuoteKindOf(cm, 3, (ParseNode?)rp[1]);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), CgtP("PM_BizarreToken", 422));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "The grammar token '%2' in the sentence %1 looked to me as " +
                    "if it might be %3, but this isn't something allowed in " +
                    "parsing grammar.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                x = IFModule.StuffGtc; xp = Specifications.FromKind(cm, cm.If.KThing);
                break;
            case 14:
                cm.Foundation.Log("$T", cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(pm, 2, w);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), CgtP("PM_UnknownToken", 434));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "I was unable to understand what you meant by the grammar token '%2' " +
                    "in the sentence %1.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                x = IFModule.StuffGtc; xp = Specifications.FromKind(cm, cm.If.KThing);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int StandardGrammarTokenC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var pm = cm.Problems;
        switch (r[0])
        {
            case 0: x = IFModule.NounTokenGtc; xp = Specifications.FromKind(cm, cm.Kinds.KObject); break;
            case 1: x = IFModule.MultiTokenGtc; xp = Specifications.FromKind(cm, cm.Kinds.KObject); break;
            case 2: x = IFModule.MultiinsideTokenGtc; xp = Specifications.FromKind(cm, cm.Kinds.KObject); break;
            case 3: x = IFModule.MultiheldTokenGtc; xp = Specifications.FromKind(cm, cm.Kinds.KObject); break;
            case 4: x = IFModule.HeldTokenGtc; xp = Specifications.FromKind(cm, cm.Kinds.KObject); break;
            case 5: x = IFModule.MultiexceptTokenGtc; xp = Specifications.FromKind(cm, cm.Kinds.KObject); break;
            case 6: x = IFModule.CreatureTokenGtc; xp = Specifications.FromKind(cm, cm.Kinds.KObject); break;
            case 7: x = IFModule.CreatureTokenGtc; xp = Specifications.FromKind(cm, cm.Kinds.KObject); break;
            case 8: x = IFModule.TopicTokenGtc; xp = Specifications.FromKind(cm, cm.Kinds.KUnderstanding); break;
            case 9:
            case 10:
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(pm, 2, w);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), CgtP("PM_UseTextNotTopic", 381));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "The grammar token '%2' in the sentence %1 would in some " +
                    "ways be the right logical way to suggest 'any words at " +
                    "all here', but Inform in actually uses the special syntax " +
                    "'[text]' for that. %P" +
                    "This is partly for historical reasons, but also because " +
                    "'[text]' is a token which can't be used in every sort of " +
                    "Understand grammar - for example, it can't be used with 'matches' " +
                    "or in descriptions of actions or in table columns; it's really " +
                    "intended only for defining new commands.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                x = IFModule.TopicTokenGtc; xp = Specifications.FromKind(cm, cm.Kinds.KUnderstanding);
                break;
            case 11:
            case 12:
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(pm, 2, w);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), CgtP("PM_UseThingNotObject", 398));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "The grammar token '%2' in the sentence %1 would in some " +
                    "ways be the right logical way to suggest 'any object at " +
                    "all here', but Inform uses the special syntax '[thing]' " +
                    "for that. (Or '[things]' if multiple objects are allowed.)");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                x = IFModule.MultiTokenGtc; xp = Specifications.FromKind(cm, cm.Kinds.KObject);
                break;
            case 13:
                CGTokens.IncompatibleChangeProblem(cm,
                    "something held", "something", "something preferably held");
                x = IFModule.HeldTokenGtc; xp = Specifications.FromKind(cm, cm.Kinds.KObject);
                break;
            case 14:
                CGTokens.IncompatibleChangeProblem(cm,
                    "things held", "things", "things preferably held");
                x = IFModule.MultiheldTokenGtc; xp = Specifications.FromKind(cm, cm.Kinds.KObject);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NamedGrammarTokenR(Wording w, ref int x, ref object? xp)
    {
        var cg = CommandGrammars.NamedTokenByName(Module!, w);
        if (cg is not null)
        {
            xp = cg;
            return 1;
        }
        return 0;
    }
}

public static partial class CGTokens
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 5/Command Grammar Tokens.w", line);

    private const string GrammarPunctuationMarks = ".,:;?!(){}[]/";

    public static CgToken? CgtOf(CompilerModule cm, Wording W, int lit)
    {
        var cgt = cm.Foundation.Memory.Create<CgToken>();
        cgt.TextOfToken = W;
        cgt.SlashDashDash = 0;
        cgt.SlashClass = 0;
        cgt.WhatTokenDescribes = null;
        cgt.GrammarTokenCode = lit != 0 ? IFModule.LiteralGtc : 0;
        cgt.TokenRelation = null;
        cgt.NounFilter = null;
        cgt.DefinedBy = null;
        cgt.NextToken = null;
        return cgt;
    }

    public static Wording Break(CompilerModule cm, WideText text, int expand)
    {
        // Reject this if it contains punctuation
        {
            bool skip = false, literalPunct = false;
            for (var i = 0; text[i] != 0; i++)
            {
                if (text[i] == '[') skip = true;
                if (text[i] == ']') skip = false;
                if (skip) continue;
                if (text[i] == '.' || text[i] == ',' ||
                    text[i] == '!' || text[i] == '?' ||
                    text[i] == ':' || text[i] == ';')
                    literalPunct = true;
            }
            if (literalPunct)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_LiteralPunctuation", 81),
                    "'understand' text cannot contain literal punctuation",
                    "or more specifically cannot contain any of these: . , ! ? : ; since they " +
                    "are already used in various ways by the parser, and would not correctly " +
                    "match here.");
                return Wordings.EmptyWording;
            }
        }
        var TW = cm.Words.Feeds.FeedWideStringFull(text, expand != 0, GrammarPunctuationMarks, true);
        // Reject this if it contains two consecutive commas
        for (var i = Wordings.FirstWn(TW); i <= Wordings.LastWn(TW) && i >= 0; i++)
            if (i < Wordings.LastWn(TW))
                if (cm.Words.Lexer.Word(i) == cm.Words.Vocabulary.CommaV &&
                    cm.Words.Lexer.Word(i + 1) == cm.Words.Vocabulary.CommaV)
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        P("PM_UnderstandCommaCommand", 94),
                        "'understand' as an action cannot involve a comma",
                        "since a command leading to an action never does. " +
                        "(Although Inform understands commands like 'PETE, LOOK' " +
                        "only the part after the comma is read as an action command: " +
                        "the part before the comma is read as the name of someone, " +
                        "according to the usual rules for parsing a name.) " +
                        "Because of the way Inform processes text with square " +
                        "brackets, this problem message is also sometimes seen " +
                        "if empty square brackets are used, as in 'Understand " +
                        "\"bless []\" as blessing.'");
                    return Wordings.EmptyWording;
                }
        // Reject this if it slashes off a numerical word
        for (var i = Wordings.FirstWn(TW); i <= Wordings.LastWn(TW) && i >= 0; i++)
            if (cm.Words.Lexer.Word(i) == cm.Words.Vocabulary.ForwardSlashV)
                if ((i < Wordings.LastWn(TW) && Numerical(cm, i + 1) != 0) ||
                    (i > Wordings.FirstWn(TW) && Numerical(cm, i - 1) != 0))
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        P("PM_SlashCutsDigits", 114),
                        "'understand' uses a slash '/' here in a way which cuts off something " +
                        "which contains only digits",
                        "and this will not do anything good. (Note that a slash in grammar " +
                        "like this means an alternative choice of word.)");
                    return Wordings.EmptyWording;
                }
        return TW;
    }

    public static int Numerical(CompilerModule cm, int wn)
    {
        var text = cm.Words.Lexer.WordText(wn);
        for (var i = 0; i < Wide.Len(text.AsSpan()); i++)
            if (!Characters.IsDigit(text[i]))
                return 0;
        return 1;
    }

    public static CgToken? Tokenise(CompilerModule cm, Wording W)
    {
        var asWideString = cm.Words.Lexer.WordText(Wordings.FirstWn(W));
        var TW = Break(cm, asWideString, 1);
        var tokens = BreakIntoTokens(cm, TW);
        if (Wordings.Empty(TW)) return null;
        if (tokens is null)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_UnderstandEmptyText", 141),
                "'understand' should be followed by text which contains at least " +
                "one word or square-bracketed token",
                "so for instance 'understand \"take [something]\" as taking' is fine, " +
                "but 'understand \"\" as the fog' is not. The same applies to the contents " +
                "of 'topic' columns in tables, since those are also instructions for " +
                "understanding.");
        }
        return tokens;
    }

    public static CgToken? BreakIntoTokens(CompilerModule cm, Wording W) => BreakIntoTokensR(cm, null, W);

    public static CgToken? BreakIntoTokensR(CompilerModule cm, CgToken? list, Wording W)
    {
        var nt = cm.If.Nonterminals.GrammarTokenBreaking;
        cm.Words.Preform.ParseNtAgainstWordRange(nt, W);
        switch (cm.Words.Nonterminals.MostRecentResult)
        {
            case 2: // NOT_APPLICABLE
                {
                    var LW = nt.GetRW(1);
                    var RW = nt.GetRW(2);
                    list = BreakIntoTokensR(cm, list, LW);
                    list = BreakIntoTokensR(cm, list, RW);
                    break;
                }
            case 1:
                cm.Words.Word.Dequote(Wordings.FirstWn(W));
                if (cm.Words.Lexer.WordText(Wordings.FirstWn(W))[0] == 0) return list;
                W = Break(cm, cm.Words.Lexer.WordText(Wordings.FirstWn(W)), 0);
                for (var i = Wordings.FirstWn(W); i <= Wordings.LastWn(W) && i >= 0; i++)
                {
                    var cgt = CgtOf(cm, Wordings.OneWord(i), 1);
                    list = AddToList(cm, cgt, list);
                }
                break;
            case 0:
                {
                    var cgt = CgtOf(cm, W, 0);
                    list = AddToList(cm, cgt, list);
                    break;
                }
        }
        return list;
    }

    public static CgToken? AddToList(CompilerModule cm, CgToken? cgt, CgToken? list)
    {
        if (list is null) return cgt;
        if (cgt is null) return list;
        var x = list;
        while (x.NextToken is not null) x = x.NextToken;
        x.NextToken = cgt;
        return list;
    }

    public static Wording Text(CompilerModule cm, CgToken? cgt) =>
        cgt is not null ? cgt.TextOfToken : Wordings.EmptyWording;

    public static int IsLiteral(CompilerModule cm, CgToken? cgt) =>
        cgt is not null && cgt.GrammarTokenCode == IFModule.LiteralGtc ? 1 : 0;

    public static int IsI6ParserToken(CompilerModule cm, CgToken? cgt) =>
        cgt is not null && cgt.GrammarTokenCode < 0 ? 1 : 0;

    public static int IsTopic(CompilerModule cm, CgToken? cgt) =>
        cgt is not null && cgt.GrammarTokenCode == IFModule.TopicTokenGtc ? 1 : 0;

    public static int IsMultiple(CompilerModule cm, CgToken? cgt)
    {
        switch (cgt!.GrammarTokenCode)
        {
            case IFModule.MultiTokenGtc:
            case IFModule.MultiinsideTokenGtc:
            case IFModule.MultiheldTokenGtc:
            case IFModule.MultiexceptTokenGtc:
                return 1;
        }
        return 0;
    }

    public static void Log(CompilerModule cm, CgToken? cgt)
    {
        var f = cm.Foundation;
        if (cgt is null) f.Log("<no-cgt>");
        else
        {
            f.Log("<CGT%d:%W", cgt.AllocationId, cgt.TextOfToken);
            if (cgt.SlashClass != 0) f.Log("/%d", cgt.SlashClass);
            if (cgt.SlashDashDash != 0) f.Log("/--");
            switch (cgt.GrammarTokenCode)
            {
                case IFModule.NamedTokenGtc: f.Log(" = named token"); break;
                case IFModule.RelatedGtc: f.Log(" = related"); break;
                case IFModule.StuffGtc: f.Log(" = stuff"); break;
                case IFModule.AnyStuffGtc: f.Log(" = any stuff"); break;
                case IFModule.AnyThingsGtc: f.Log(" = any things"); break;
                case IFModule.NounTokenGtc: f.Log(" = noun"); break;
                case IFModule.MultiTokenGtc: f.Log(" = multi"); break;
                case IFModule.MultiinsideTokenGtc: f.Log(" = multiinside"); break;
                case IFModule.MultiheldTokenGtc: f.Log(" = multiheld"); break;
                case IFModule.HeldTokenGtc: f.Log(" = held"); break;
                case IFModule.CreatureTokenGtc: f.Log(" = creature"); break;
                case IFModule.TopicTokenGtc: f.Log(" = topic"); break;
                case IFModule.MultiexceptTokenGtc: f.Log(" = multiexcept"); break;
            }
            f.Log(">");
        }
    }

    public static void IncompatibleChangeProblem(CompilerModule cm, string? tokenTried, string? tokenInstead, string? tokenBetter)
    {
        var pm = cm.Problems;
        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
        Quiddity.Problems.Problems.QuoteText(pm, 2, tokenTried);
        Quiddity.Problems.Problems.QuoteText(pm, 3, tokenInstead);
        Quiddity.Problems.Problems.QuoteText(pm, 4, tokenBetter);
        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_ObsoleteHeldTokens", 451));
        Quiddity.Problems.Problems.IssueProblemSegment(pm,
            "In the sentence %1, you used the '[%2]' as a token, which was " +
            "allowed in the early Public Beta versions of Inform 7, but became " +
            "out of date in August 2006.%L A change was then made so that if an " +
            "action needed to apply to something which was carried, this would " +
            "now be specified when the action is created - not in the Understand " +
            "line for it. For instance, one might say 'Dismantling is an action " +
            "which applies to one carried thing', instead of '...which applies " +
            "to one thing', and then write grammar such as 'Understand \"dismantle " +
            "[something] as dismantling' instead of '...[something held]...'. " +
            "So you probably need to change your '[%2]' token to '[%3]', and " +
            "change the action's definition (unless it is a built-in action " +
            "such as 'dropping'). An alternative, though, for fine-tuning is to " +
            "change it to '[%4]', which allows anything to be Understood, but " +
            "in cases of ambiguity tends to guess that something held is more " +
            "likely to be what the player means than something not held.");
        Quiddity.Problems.Problems.IssueProblemEnd(pm);
    }

    // Upstream's paragraph "Make sure the result is a description with one free variable".
    private static ParseNode? CheckOneFreeVariable(CompilerModule cm, ParseNode? result)
    {
        var prop = Specifications.ToProposition(cm, result);
        if (prop is not null && Quiddity.Calculus.Binding.NumberFree(cm.Calculus, prop) != 1)
        {
            cm.Foundation.Log("So $P and $D\n", result, prop);
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_FilterQuantified", 533),
                "the [any ...] doesn't clearly give a description in the '...' part",
                "where I was expecting something like '[any vehicle]'.");
            result = Specifications.FromKind(cm, cm.Kinds.KObject);
        }
        return result;
    }

    public static ParseNode? Determine(CompilerModule cm, CgToken? cgt, int depth)
    {
        if (IsLiteral(cm, cgt) != 0) return null;

        cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.GrammarToken, Text(cm, cgt));
        cgt!.GrammarTokenCode = cm.Words.Nonterminals.MostRecentResult;
        var result = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;

        switch (cgt.GrammarTokenCode)
        {
            case IFModule.NamedTokenGtc:
                cgt.DefinedBy = ParsingPlugin.RvalueToCommandGrammar(cm, result);
                result = CommandGrammars.Determine(cm, cgt.DefinedBy, depth + 1);
                break;
            case IFModule.AnyStuffGtc:
                result = CheckOneFreeVariable(cm, result);
                cgt.NounFilter = NounFilterTokens.New(cm, result, 1, 0);
                break;
            case IFModule.AnyThingsGtc:
                result = CheckOneFreeVariable(cm, result);
                cgt.NounFilter = NounFilterTokens.New(cm, result, 1, 1);
                break;
            case IFModule.RelatedGtc:
                {
                    cgt.TokenRelation = Rvalues.ToBinaryPredicate(cm, result);
                    var K = BinaryPredicates.TermKind(cm.Calculus, cgt.TokenRelation, 0);
                    if (K is null) K = cm.Kinds.KObject;
                    result = Specifications.FromKind(cm, K);
                    break;
                }
            case IFModule.StuffGtc:
                {
                    result = CheckOneFreeVariable(cm, result);
                    var any = 1;
                    if (KindsBehaviour.IsObjectOfKind(cm.Kinds, Specifications.ToKind(cm, result), cm.If.KThing))
                        any = 0;
                    cgt.NounFilter = NounFilterTokens.New(cm, result, any, 0);
                    break;
                }
            default:
                Node.SetText(result, Text(cm, cgt));
                break;
        }

        if (result is not null)
        {
            // Vet the grammar token determination for parsability at run-time
            if (Specifications.IsDescription(cm, result) != 0)
            {
                var K = Specifications.ToKind(cm, result);
                if (cm.Kinds.KUnderstanding is not null &&
                    !KindsBehaviour.IsObject(cm.Kinds, K) &&
                    !Quiddity.Kinds.Kinds.Eq(K, cm.Kinds.KUnderstanding) &&
                    !KindsBehaviour.IsUnderstandable(cm.Kinds, K))
                {
                    var pm = cm.Problems;
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    Quiddity.Problems.Problems.QuoteWording(pm, 2, Text(cm, cgt));
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_UnparsableKind", 548));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "The grammar token '%2' in the sentence %1 invites me to understand " +
                        "values typed by the player during play but for a kind of value which " +
                        "is beyond my ability. Generally speaking, the allowable kinds of value " +
                        "are number, time, text and any new kind of value you may have created - " +
                        "but not, for instance, scene or rule.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    result = Specifications.FromKind(cm, cm.Kinds.KObject);
                }
            }
        }
        cgt.WhatTokenDescribes = result;
        return cgt.WhatTokenDescribes;
    }

    public static int ScoreBonus(CompilerModule cm, CgToken? cgt)
    {
        if (cgt is null) InternalErrorException.Raise("no cgt", "inform7/if-module/Chapter 5/Command Grammar Tokens.w", 569);
        if (cgt!.GrammarTokenCode == IFModule.UndeterminedGtc) InternalErrorException.Raise("undetermined", "inform7/if-module/Chapter 5/Command Grammar Tokens.w", 570);
        var gtc = cgt.GrammarTokenCode;
        switch (gtc)
        {
            case IFModule.StuffGtc: return 5;
            case IFModule.NounTokenGtc: return 1;
            case IFModule.MultiTokenGtc: return 1;
            case IFModule.MultiinsideTokenGtc: return 2;
            case IFModule.MultiheldTokenGtc: return 3;
            case IFModule.HeldTokenGtc: return 4;
            case IFModule.CreatureTokenGtc: return 1;
            case IFModule.TopicTokenGtc: return 0;
            case IFModule.MultiexceptTokenGtc: return 3;
        }
        return 1;
    }

    public static Kind? VerifyAndFindKind(CompilerModule cm, CgToken? cgt, int codeMode, int consultMode)
    {
        if (IsLiteral(cm, cgt) != 0) return null;

        if (cgt!.TokenRelation is not null)
        {
            VerifyRelationToken(cm, cgt.TokenRelation, Text(cm, cgt));
            return null;
        }

        if (cgt.DefinedBy is not null) return CommandGrammars.GetKindMatched(cm, cgt.DefinedBy);

        var spec = cgt.WhatTokenDescribes;
        if (Node.Is(spec, (uint)CoreModule.ConstantNt))
        {
            if (Rvalues.IsObject(cm, spec) != 0) return cm.Kinds.KObject;
            return Rvalues.ToKind(cm, spec);
        }

        if (Descriptions.IsComplex(cm, spec) != 0)
        {
            var pm = cm.Problems;
            Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(pm, 2, Text(cm, cgt));
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_OverComplexToken", 611));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "The grammar you give in %1 contains a token which is just too complicated - " +
                "%2. %PFor instance, a token using subordinate clauses - such as '[a person " +
                "who can see the player]' will probably not be allowed.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
        }

        if (consultMode != 0 && IsTopic(cm, cgt) != 0)
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_TextTokenRestricted", 621),
                "the '[text]' token is not allowed with 'matches' or in table columns",
                "as it is just too complicated to sort out: a '[text]' is supposed to " +
                "extract a snippet from the player's command, but here we already have " +
                "a snippet, and don't want to snip it further.");

        if (Specifications.IsDescription(cm, spec) != 0) return Specifications.ToKind(cm, spec);

        return null;
    }

    public static void VerifyRelationToken(CompilerModule cm, BinaryPredicate? bp, Wording W)
    {
        var pm = cm.Problems;
        var c = cm.Calculus;
        if (bp == c.REquality)
        {
            Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(pm, 2, W);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_RelatedByEquality", 642));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "The grammar you give in %1 contains a token %2 which would create a circularity. " +
                "To follow this, I'd have to compute forever.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
            return;
        }

        var rev = BinaryPredicates.GetReversal(c, bp);
        if (bp == cm.If.RContainment || rev == cm.If.RContainment ||
            bp == cm.If.RSupport || rev == cm.If.RSupport ||
            bp == c.AHasBPredicate || rev == c.AHasBPredicate ||
            bp == cm.If.RWearing || rev == cm.If.RWearing ||
            bp == cm.If.RCarrying || rev == cm.If.RCarrying ||
            bp == cm.If.RIncorporation || rev == cm.If.RIncorporation)
            return;

        if (BinaryPredicates.GetTestFunction(bp!) is not null ||
            BinaryPredicates.GetTestFunction(rev!) is not null)
        {
            var K = BinaryPredicates.TermKind(c, bp, 1);
            if (!KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
            {
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(pm, 2, W);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                    P("PM_GrammarValueRelation", 665));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "The grammar you give in %1 contains a token which relates things to values " +
                    "- %2. At present, this is not allowed: only relations between kinds of " +
                    "object can be used in 'Understand' tokens.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
            return;
        }

        var prn = ExplicitRelations.GetI6StorageProperty(cm, bp);
        var reverse = false;
        if (BinaryPredicates.IsTheWrongWayRound(bp)) reverse = true;
        if (ExplicitRelations.GetFormOfRelation(cm, bp) == AssertionsModule.RelationVtoO)
            reverse = !reverse;
        if (prn is not null)
        {
            if (!reverse)
            {
                var K = BinaryPredicates.TermKind(c, bp, 1);
                if (!KindsBehaviour.IsObject(cm.Kinds, K))
                {
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    Quiddity.Problems.Problems.QuoteWording(pm, 2, W);
                    CoreProblems.QuoteKind(cm, 3, K);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        P("PM_GrammarValueRelation2", 688));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "The grammar you give in %1 contains a token which relates things " +
                        "to values - %2. (It would need to match the name of %3, which isn't " +
                        "a kind of thing.) At present, this is not allowed: only relations " +
                        "between kinds of object can be used in 'Understand' tokens.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                }
            }
            return;
        }

        cm.Foundation.Log("Trouble with: $2\n", bp);
        cm.Foundation.Log("Whose reversal is: $2\n", BinaryPredicates.GetReversal(c, bp));
        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
        Quiddity.Problems.Problems.QuoteWording(pm, 2, W);
        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
            P("PM_GrammarTokenCowardice", 705));
        Quiddity.Problems.Problems.IssueProblemSegment(pm,
            "The grammar you give in %1 contains a token which uses a relation I'm unable " +
            "to test - %2.");
        Quiddity.Problems.Problems.IssueProblemEnd(pm);
    }
}
