// Ported from Inform 7, values module: Chapter 4/Enter the S-Parser.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesNonterminals
{
    /// <summary><c>&lt;s-plain-text&gt;</c>: any text at all, as an unknown specification.</summary>
    private int SPlainTextR(Wording w, ref int x, ref object? xp)
    {
        xp = Specifications.NewUNKNOWN(Module!, w);
        return 1;
    }

    /// <summary><c>&lt;s-plain-text-with-equals&gt;</c>: text in which some word contains an equals sign.</summary>
    private int SPlainTextWithEqualsR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        if (Wordings.Nonempty(w))
            for (var i = w.First; i <= w.Last; i++)
            {
                var p = cm.Words.Lexer.WordRawText(i);
                for (var j = 0; p[j] != 0; j++)
                    if (p[j] == '=')
                    {
                        xp = Specifications.NewUNKNOWN(cm, w);
                        return 1;
                    }
            }
        return 0;
    }

    private int SValueR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var spec = PreformCache.Parse(cm.Syntax, w, 0, SValueUncached);
        if (Node.Is(spec, NodeType.UnknownNt)) return 0;
        xp = spec;
        return 1;
    }

    private int SConditionR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        LocalVariables.MakeNecessaryCallings(cm, w);
        var spec = PreformCache.Parse(cm.Syntax, w, 1, SConditionUncached);
        if (Node.Is(spec, NodeType.UnknownNt)) return 0;
        xp = spec;
        return 1;
    }

    private int SNonActionConditionR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        LocalVariables.MakeNecessaryCallings(cm, w);
        var oldState = ParseActionPatterns.EnterMode(cm, IFModule.SuppressApParsing);
        var spec = PreformCache.Parse(cm.Syntax, w, 2, SConditionUncached);
        ParseActionPatterns.RestoreMode(cm, oldState);
        if (Node.Is(spec, NodeType.UnknownNt)) return 0;
        xp = spec;
        return 1;
    }

    private int STypeExpressionR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var spec = PreformCache.Parse(cm.Syntax, w, 3, STypeExpressionUncached);
        if (Node.Is(spec, NodeType.UnknownNt)) return 0;
        xp = spec;
        return 1;
    }

    private int SDescriptiveTypeExpressionR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var spec = PreformCache.Parse(cm.Syntax, w, 4, SDescriptiveTypeExpressionUncached);
        if (Node.Is(spec, NodeType.UnknownNt)) return 0;
        xp = spec;
        return 1;
    }

    /// <summary>
    /// <c>&lt;s-phrase-token-type&gt;</c>: <c>&lt;s-descriptive-type-expression&gt;</c>, parsed
    /// in phrase token mode, so that kind variables are read as formal prototypes.
    /// </summary>
    private int SPhraseTokenTypeR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var s = cm.Kinds.KindParsingMode;
        cm.Kinds.KindParsingMode = KindsTextual.PhraseTokenKindParsing;
        var t = cm.Words.Preform.ParseNtAgainstWordRange(SDescriptiveTypeExpression, w);
        cm.Kinds.KindParsingMode = s;
        if (t != 0)
        {
            x = cm.Words.Nonterminals.MostRecentResult;
            xp = cm.Words.Nonterminals.MostRecentResultP;
            return 1;
        }
        return 0;
    }

    private static int STypeExpressionOrValueC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SExplicitActionR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        ParseNode? s = null;
        var saved = ParseActionPatterns.EnterMode(cm, IFModule.PermitTryingOmission);
        if (cm.Words.Preform.ParseNtAgainstWordRange(SConditionUncached, w) != 0)
            s = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
        ParseActionPatterns.RestoreMode(cm, saved);
        if (s is not null)
        {
            if (Rvalues.IsCONSTANTOfKind(cm, s, cm.If.KStoredAction) != 0)
            {
                xp = s;
                return 1;
            }
            if (AConditions.IsActionTESTVALUE(cm, s) != 0)
            {
                xp = s.Down;
                return 1;
            }
            return 0;
        }
        return 0;
    }

    private int SConstantActionR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        ParseNode? s = null;
        var was = ParseActionPatterns.EnterMode(cm,
            IFModule.ForbidNonconstantActionParameters + IFModule.PermitTryingOmission);
        if (cm.Words.Preform.ParseNtAgainstWordRange(SConditionUncached, w) != 0)
            s = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
        ParseActionPatterns.RestoreMode(cm, was);
        if (s is not null)
        {
            if (Rvalues.IsCONSTANTOfKind(cm, s, cm.If.KStoredAction) != 0)
            {
                xp = s;
                return 1;
            }
            if (AConditions.IsActionTESTVALUE(cm, s) != 0)
            {
                xp = s.Down;
                return 1;
            }
            return 0;
        }
        return 0;
    }
}

public static partial class SParser
{
    public static void ParseVoidPhrase(CompilerModule cm, ParseNode? p) => ParsePhraseInner(cm, p, 0);

    public static void ParseSayTerm(CompilerModule cm, ParseNode? p) => ParsePhraseInner(cm, p, 1);

    /// <summary>
    /// Parses the text of a node in the structural parse tree of a function as a
    /// command (or a say term), and glues the invocation list made below the S-node
    /// back into the tree, throwing away the S-node itself.
    /// </summary>
    public static void ParsePhraseInner(CompilerModule cm, ParseNode? p, int asSayTerm)
    {
        if (p is null) InternalErrorException.Raise("no node to parse", "inform7/values-module/Chapter 4/Enter the S-Parser.w", 152);
        p!.Down = null;
        if (Wordings.Nonempty(Node.GetText(p)))
        {
            ParseNode? results = null;
            var nts = cm.Values.Nonterminals;
            if (asSayTerm == 0 && cm.Words.Preform.ParseNtAgainstWordRange(nts.SCommand, Node.GetText(p)) != 0)
                results = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
            if (asSayTerm != 0 && cm.Words.Preform.ParseNtAgainstWordRange(nts.SSayCommand, Node.GetText(p)) != 0)
                results = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
            if (results is not null && results.Down is not null) p.Down = results.Down.Down;
        }
    }
}
