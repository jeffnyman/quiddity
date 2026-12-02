// Ported from Inform 7, inter/building-module: Chapter 2/Tokenisation.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Building;

/// <summary>
/// Turning textual code written in Inform 6 syntax into a run of tokens under a single
/// expression node (upstream's <c>Tokenisation::</c>).
/// </summary>
public static class Tokenisation
{
    // The states of the scanner.
    private const int NoTokstate = 1;
    private const int CommentTokstate = 2;
    private const int DquotedTokstate = 3;
    private const int SquotedTokstate = 4;
    private const int WhiteTokstate = 5;
    private const int TokTokstate = 6;

    // Modifiers for the placeholders *1, *2, ... in abbreviated notation.
    public const int GiveKindIdIssbm = 1;
    public const int GiveComparisonRoutineIssbm = 2;
    public const int DereferencePropertyIssbm = 4;
    public const int AdoptLocalStackFrameIssbm = 8;
    public const int CastToKindOfOtherTermIssbm = 16;
    public const int ByReferenceIssbm = 32;
    public const int LvalueContextIssbm = 64;
    public const int StorageAsFunctionIssbm = 128;

    // The *_XBIP pseudo-primitives, for operators and statements which do not
    // correspond directly to Inter primitives.
    public const uint HasXbip = 10000;
    public const uint HasntXbip = 10001;
    public const uint ReadXbip = 10002;
    public const uint OwnerkindXbip = 10003;
    public const uint LowestXbipValue = HasXbip;
    public const uint HighestXbipValue = OwnerkindXbip;

    public static void Go(InterSchema sch, TextStream? from, int pos, bool abbreviated,
        int noQuotedInames, object?[]? quotedInames)
    {
        InterSchemaToken? precedingToken = null;

        var definitionLength = Str.Len(from);
        var lineOffset = 0;
        var currentRaw = Str.New();
        var tokeniserState = NoTokstate;
        for (; pos < definitionLength; pos++)
        {
            var c = Str.GetAt(from, pos);
            if (Characters.IsWhitespace(c))
            {
                if (c == '\n') lineOffset++;
                if (tokeniserState == TokTokstate || tokeniserState == NoTokstate)
                {
                    AbsorbRawMaterialIfAny();
                    tokeniserState = WhiteTokstate;
                    Streams.PutC(' ', currentRaw);
                }
            }
            else
            {
                if (tokeniserState == WhiteTokstate)
                {
                    AbsorbRawMaterialIfAny();
                    tokeniserState = NoTokstate;
                }
            }

            switch (tokeniserState)
            {
                case DquotedTokstate:
                    if (c == '"')
                    {
                        AbsorbRawMaterialForSure();
                        tokeniserState = NoTokstate;
                    }
                    else
                    {
                        Streams.PutC(c, currentRaw);
                    }
                    break;
                case SquotedTokstate:
                    {
                        var endsHere = false;
                        if (c == '\'')
                        {
                            endsHere = true;
                            if (Str.Len(currentRaw) == 0 && Str.GetAt(from, pos + 1) == '\'')
                                endsHere = false;
                        }
                        if (endsHere)
                        {
                            AbsorbRawMaterialForSure();
                            tokeniserState = NoTokstate;
                        }
                        else
                        {
                            Streams.PutC(c, currentRaw);
                        }
                        break;
                    }
                case CommentTokstate:
                    if (c == '\n') tokeniserState = NoTokstate;
                    break;
                case WhiteTokstate:
                    break;
                default:
                    if (c == '!')
                    {
                        AbsorbRawMaterialIfAny();
                        tokeniserState = CommentTokstate;
                        break;
                    }
                    if (c == '"')
                    {
                        AbsorbRawMaterialIfAny();
                        tokeniserState = DquotedTokstate;
                        break;
                    }
                    if (c == '\'')
                    {
                        AbsorbRawMaterialIfAny();
                        tokeniserState = SquotedTokstate;
                        break;
                    }
                    if (c == '{' && !abbreviated)
                        LookForAPossibleBracing();
                    else if (c == '*' && abbreviated)
                        LookForAPossibleAbbreviatedCommand();
                    else if (c == '(' && Str.GetAt(from, pos + 1) == '+' && !abbreviated)
                        LookForAPossibleInform7Fragment();
                    else AbsorbARawCharacter(c);
                    break;
            }
        }
        AbsorbRawMaterialIfAny();

        void AbsorbARawCharacter(uint ch)
        {
            tokeniserState = TokTokstate;
            Streams.PutC(ch, currentRaw);
        }

        void AbsorbRawMaterialIfAny()
        {
            if (Str.Len(currentRaw) > 0) AbsorbRawMaterialForSure();
            tokeniserState = NoTokstate;
        }

        void AbsorbRawMaterialForSure()
        {
            switch (tokeniserState)
            {
                case WhiteTokstate:
                    InterSchemas.AddToken(sch,
                        InterSchemas.NewToken(InterSchemas.WhiteSpaceIstt, Str.Literal(" "), 0, 0, -1, lineOffset));
                    break;
                case DquotedTokstate:
                    DeEscapeText(currentRaw);
                    InterSchemas.AddToken(sch,
                        InterSchemas.NewToken(InterSchemas.DquotedIstt, currentRaw, 0, 0, -1, lineOffset));
                    break;
                case SquotedTokstate:
                    DeEscapeSqText(currentRaw);
                    InterSchemas.AddToken(sch,
                        InterSchemas.NewToken(InterSchemas.SquotedIstt, currentRaw, 0, 0, -1, lineOffset));
                    break;
                default:
                    LookForIndividualTokens();
                    break;
            }
            Str.Clear(currentRaw);
            tokeniserState = NoTokstate;
        }

        // Material in (+ ... +) notation is an interpolation of I7 source text; the
        // empty interpolation is legal, but produces no token.
        void LookForAPossibleInform7Fragment()
        {
            int savePos = pos;
            var accept = false;
            var sourceTextFragment = Str.New();
            pos += 2;
            while (Str.GetAt(from, pos) != 0)
            {
                if (Str.GetAt(from, pos - 1) == '+' && Str.GetAt(from, pos) == ')')
                {
                    Str.DeleteLastCharacter(sourceTextFragment);
                    accept = true;
                    break;
                }
                Streams.PutC(Str.GetAt(from, pos++), sourceTextFragment);
            }
            if (accept)
            {
                AbsorbRawMaterialIfAny();
                if (Str.Len(sourceTextFragment) > 0)
                    InterSchemas.AddToken(sch,
                        InterSchemas.NewToken(InterSchemas.I7Istt, sourceTextFragment, 0, 0, -1, lineOffset));
            }
            else
            {
                AbsorbARawCharacter('(');
                pos = savePos;
            }
        }

        void LookForAPossibleBracing()
        {
            int savePos = pos++;
            var accept = false;
            var bracing = Str.New();
            while (true)
            {
                var ch = Str.GetAt(from, pos);
                if (ch == 0) break;
                if (ch == '}')
                {
                    accept = true;
                    break;
                }
                Streams.PutC(ch, bracing);
                pos++;
            }
            var first = Str.GetFirstChar(bracing);
            if (accept && first != ' ' && first != '\t' && first != '\n' && first != '|')
            {
                AbsorbRawMaterialIfAny();
                ParseABracingIntoAnInlineCommand(bracing);
            }
            else
            {
                AbsorbARawCharacter('{');
                pos = savePos;
            }
        }

        void ParseABracingIntoAnInlineCommand(TextStream bracing)
        {
            var t = InterSchemas.NewToken(InterSchemas.InlineIstt, bracing, 0, 0, -1, lineOffset);
            t.Bracing = Str.Duplicate(bracing);
            t.Command = Str.New();
            t.Operand = Str.New();
            t.Operand2 = Str.New();
            DecomposeTheBracing(t);
            if (Str.Len(t.Command) > 0)
            {
                int ic = InterSchemas.UnknownIsinc, sc = InterSchemas.NoIsinsc;
                if (Str.EqWideString(t.Command, "primitive-definition"))
                {
                    ic = InterSchemas.PrimitiveDefinitionIsinc;
                    if (Str.EqWideString(t.Operand, "repeat-through")) sc = InterSchemas.RepeatThroughIsinsc;
                    else if (Str.EqWideString(t.Operand, "repeat-through-list")) sc = InterSchemas.RepeatThroughListIsinsc;
                    else if (Str.EqWideString(t.Operand, "number-of")) sc = InterSchemas.NumberOfIsinsc;
                    else if (Str.EqWideString(t.Operand, "random-of")) sc = InterSchemas.RandomOfIsinsc;
                    else if (Str.EqWideString(t.Operand, "total-of")) sc = InterSchemas.TotalOfIsinsc;
                    else if (Str.EqWideString(t.Operand, "extremal")) sc = InterSchemas.ExtremalIsinsc;
                    else if (Str.EqWideString(t.Operand, "function-application")) sc = InterSchemas.FunctionApplicationIsinsc;
                    else if (Str.EqWideString(t.Operand, "description-application")) sc = InterSchemas.DescriptionApplicationIsinsc;
                    else if (Str.EqWideString(t.Operand, "solve-equation")) sc = InterSchemas.SolveEquationIsinsc;
                    else if (Str.EqWideString(t.Operand, "switch")) sc = InterSchemas.SwitchIsinsc;
                    else if (Str.EqWideString(t.Operand, "break")) sc = InterSchemas.BreakIsinsc;
                    else if (Str.EqWideString(t.Operand, "verbose-checking")) sc = InterSchemas.VerboseCheckingIsinsc;
                }
                else if (Str.EqWideString(t.Command, "new")) ic = InterSchemas.NewIsinc;
                else if (Str.EqWideString(t.Command, "new-list-of")) ic = InterSchemas.NewListOfIsinc;
                else if (Str.EqWideString(t.Command, "printing-routine")) ic = InterSchemas.PrintingRoutineIsinc;
                else if (Str.EqWideString(t.Command, "ranger-routine")) ic = InterSchemas.RangerRoutineIsinc;
                else if (Str.EqWideString(t.Command, "indexing-routine")) ic = InterSchemas.IndexingRoutineIsinc;
                else if (Str.EqWideString(t.Command, "next-routine")) ic = InterSchemas.NextRoutineIsinc;
                else if (Str.EqWideString(t.Command, "previous-routine")) ic = InterSchemas.PreviousRoutineIsinc;
                else if (Str.EqWideString(t.Command, "strong-kind")) ic = InterSchemas.StrongKindIsinc;
                else if (Str.EqWideString(t.Command, "weak-kind")) ic = InterSchemas.WeakKindIsinc;
                else if (Str.EqWideString(t.Command, "object-kind")) ic = InterSchemas.ObjectKindIsinc;
                else if (Str.EqWideString(t.Command, "backspace")) ic = InterSchemas.BackspaceIsinc;
                else if (Str.EqWideString(t.Command, "erase")) ic = InterSchemas.EraseIsinc;
                else if (Str.EqWideString(t.Command, "open-brace")) ic = InterSchemas.OpenBraceIsinc;
                else if (Str.EqWideString(t.Command, "close-brace")) ic = InterSchemas.CloseBraceIsinc;
                else if (Str.EqWideString(t.Command, "label")) ic = InterSchemas.LabelIsinc;
                else if (Str.EqWideString(t.Command, "counter")) ic = InterSchemas.CounterIsinc;
                else if (Str.EqWideString(t.Command, "counter-storage")) ic = InterSchemas.CounterStorageIsinc;
                else if (Str.EqWideString(t.Command, "counter-up")) ic = InterSchemas.CounterUpIsinc;
                else if (Str.EqWideString(t.Command, "counter-down")) ic = InterSchemas.CounterDownIsinc;
                else if (Str.EqWideString(t.Command, "counter-makes-array")) ic = InterSchemas.CounterMakesArrayIsinc;
                else if (Str.EqWideString(t.Command, "by-reference")) ic = InterSchemas.ByReferenceIsinc;
                else if (Str.EqWideString(t.Command, "by-reference-blank-out")) ic = InterSchemas.ByReferenceBlankOutIsinc;
                else if (Str.EqWideString(t.Command, "reference-exists")) ic = InterSchemas.ReferenceExistsIsinc;
                else if (Str.EqWideString(t.Command, "lvalue-by-reference")) ic = InterSchemas.LvalueByReferenceIsinc;
                else if (Str.EqWideString(t.Command, "by-value")) ic = InterSchemas.ByValueIsinc;
                else if (Str.EqWideString(t.Command, "make-true")) ic = InterSchemas.MakeTrueIsinc;
                else if (Str.EqWideString(t.Command, "box-quotation-text")) ic = InterSchemas.BoxQuotationTextIsinc;
                else if (Str.EqWideString(t.Command, "try-action")) ic = InterSchemas.TryActionIsinc;
                else if (Str.EqWideString(t.Command, "try-action-silently")) ic = InterSchemas.TryActionSilentlyIsinc;
                else if (Str.EqWideString(t.Command, "return-value")) ic = InterSchemas.ReturnValueIsinc;
                else if (Str.EqWideString(t.Command, "return-value-from-rule")) ic = InterSchemas.ReturnValueFromRuleIsinc;
                else if (Str.EqWideString(t.Command, "property-holds-block-value")) ic = InterSchemas.PropertyHoldsBlockValueIsinc;
                else if (Str.EqWideString(t.Command, "mark-event-used")) ic = InterSchemas.MarkEventUsedIsinc;
                else if (Str.EqWideString(t.Command, "rtp-code")) ic = InterSchemas.RtpCodeIsinc;
                else if (Str.EqWideString(t.Command, "rtp-location")) ic = InterSchemas.RtpLocationIsinc;
                else if (Str.EqWideString(t.Command, "my")) ic = InterSchemas.MyIsinc;
                else if (Str.EqWideString(t.Command, "unprotect")) ic = InterSchemas.UnprotectIsinc;
                else if (Str.EqWideString(t.Command, "copy")) ic = InterSchemas.CopyIsinc;
                else if (Str.EqWideString(t.Command, "initialise")) ic = InterSchemas.InitialiseIsinc;
                else if (Str.EqWideString(t.Command, "matches-description")) ic = InterSchemas.MatchesDescriptionIsinc;
                else if (Str.EqWideString(t.Command, "match-right-relation-domain")) ic = InterSchemas.MatchRightRelationDomainIsinc;
                else if (Str.EqWideString(t.Command, "match-left-relation-domain")) ic = InterSchemas.MatchLeftRelationDomainIsinc;
                else if (Str.EqWideString(t.Command, "now-matches-description")) ic = InterSchemas.NowMatchesDescriptionIsinc;
                else if (Str.EqWideString(t.Command, "arithmetic-operation")) ic = InterSchemas.ArithmeticOperationIsinc;
                else if (Str.EqWideString(t.Command, "say")) ic = InterSchemas.SayIsinc;
                else if (Str.EqWideString(t.Command, "show-me")) ic = InterSchemas.ShowMeIsinc;
                else if (Str.EqWideString(t.Command, "segment-count")) ic = InterSchemas.SegmentCountIsinc;
                else if (Str.EqWideString(t.Command, "final-segment-marker")) ic = InterSchemas.FinalSegmentMarkerIsinc;
                else if (Str.EqWideString(t.Command, "list-together"))
                {
                    ic = InterSchemas.ListTogetherIsinc;
                    if (Str.EqWideString(t.Operand, "unarticled")) sc = InterSchemas.UnarticledIsinsc;
                    else if (Str.EqWideString(t.Operand, "articled")) sc = InterSchemas.ArticledIsinsc;
                }
                else if (Str.EqWideString(t.Command, "rescale")) ic = InterSchemas.RescaleIsinc;
                t.InlineCommand = ic;
                t.InlineSubcommand = sc;
            }

            InterSchemas.AddToken(sch, t);
            precedingToken = t;
        }

        // A bracing can be {-command}, {-command:operand}, {-command:operand:operand2},
        // {-command:operand<property name}, {-command:operand>property name}, or other text.
        void DecomposeTheBracing(InterSchemaToken t)
        {
            var extremalPropertyParser = sch.Owner.ExtremalPropertyParser;
            var pname = Str.New();
            if (Str.GetFirstChar(t.Bracing) == '-')
            {
                var portion = 1;
                for (int i = 1, L = Str.Len(t.Bracing); i < L; i++)
                {
                    var ch = Str.GetAt(t.Bracing, i);
                    switch (portion)
                    {
                        case 1:
                            if (ch == ':') portion = 2;
                            else Streams.PutC(ch, t.Command);
                            break;
                        case 2:
                            if (ch == ':') portion = 3;
                            else if (extremalPropertyParser is not null && ch == '<')
                            {
                                t.ExtremalPropertySign = ParsingSchemas.MeasureTOrLess;
                                portion = 4;
                            }
                            else if (extremalPropertyParser is not null && ch == '>')
                            {
                                t.ExtremalPropertySign = ParsingSchemas.MeasureTOrMore;
                                portion = 4;
                            }
                            else Streams.PutC(ch, t.Operand);
                            break;
                        case 3:
                            Streams.PutC(ch, t.Operand2);
                            break;
                        case 4:
                            Streams.PutC(ch, pname);
                            break;
                    }
                }
                if (extremalPropertyParser is not null && t.ExtremalPropertySign != ParsingSchemas.MeasureTExactly)
                {
                    var property = extremalPropertyParser(pname);
                    if (property is not null) t.ExtremalProperty = property;
                }
                Str.Copy(t.Bracing, t.Operand);
            }
        }

        // In abbreviated prototypes, *1 and *2 are placeholders, with modifiers.
        void LookForAPossibleAbbreviatedCommand()
        {
            var at = pos;
            var ch = Str.GetAt(from, ++at);
            var issBitmap = 0;
            switch (ch)
            {
                case '!':
                    I6Errors.IssueAtNode(sch.NodeTree!, "the '*!' schema notation has been abolished");
                    break;
                case '%':
                    issBitmap |= LvalueContextIssbm;
                    ch = Str.GetAt(from, ++at);
                    break;
                case '$':
                    issBitmap |= StorageAsFunctionIssbm;
                    ch = Str.GetAt(from, ++at);
                    break;
                case '#':
                    issBitmap |= GiveKindIdIssbm;
                    ch = Str.GetAt(from, ++at);
                    break;
                case '_':
                    issBitmap |= GiveComparisonRoutineIssbm;
                    ch = Str.GetAt(from, ++at);
                    break;
                case '+':
                    issBitmap |= DereferencePropertyIssbm;
                    ch = Str.GetAt(from, ++at);
                    break;
                case '|':
                    issBitmap |= DereferencePropertyIssbm + LvalueContextIssbm;
                    ch = Str.GetAt(from, ++at);
                    break;
                case '?':
                    issBitmap |= AdoptLocalStackFrameIssbm;
                    ch = Str.GetAt(from, ++at);
                    break;
                case '<':
                    issBitmap |= CastToKindOfOtherTermIssbm;
                    ch = Str.GetAt(from, ++at);
                    break;
                case '^':
                    issBitmap |= AdoptLocalStackFrameIssbm + ByReferenceIssbm;
                    ch = Str.GetAt(from, ++at);
                    break;
                case '>':
                    issBitmap |= ByReferenceIssbm;
                    ch = Str.GetAt(from, ++at);
                    break;
            }
            if (Characters.IsDigit(ch))
            {
                AbsorbRawMaterialIfAny();
                var T = Str.New();
                for (var i = pos; i <= at; i++) Streams.PutC(Str.GetAt(from, i), T);
                var t = InterSchemas.NewToken(InterSchemas.InlineIstt, T, 0, 0, -1, lineOffset);
                t.Bracing = Str.Duplicate(T);
                t.InlineCommand = InterSchemas.SubstituteIsinc;
                t.InlineModifiers = issBitmap;
                t.ConstantNumber = (int)ch - '1';
                InterSchemas.AddToken(sch, t);
                precedingToken = t;
                pos = at;
            }
            else if (ch == '&')
            {
                var t = InterSchemas.NewToken(InterSchemas.InlineIstt, Str.Literal("*&"), 0, 0, -1, lineOffset);
                t.Bracing = Str.Literal("*&");
                t.InlineCommand = InterSchemas.CombineIsinc;
                t.InlineModifiers = issBitmap;
                InterSchemas.AddToken(sch, t);
                precedingToken = t;
                pos = at;
            }
            else if (ch == '-')
            {
                I6Errors.IssueAtNode(sch.NodeTree!, "the '*-' schema notation has been abolished");
            }
            else if (ch == '*')
            {
                AbsorbARawCharacter('*');
                pos = at;
            }
            else
            {
                AbsorbARawCharacter('{');
            }
        }

        // Raw I6 code outside quotation marks and commentary, with no bracings or I7
        // interpolations: we break it off at the start of each new token.
        void LookForIndividualTokens()
        {
            var L = Str.Len(currentRaw);
            var cStart = 0;
            var escaped = false;
            for (var p = 0; p < L; p++)
            {
                uint c1 = Str.GetAt(currentRaw, p), c2 = 0, c3 = 0;
                if (p < L - 1) c2 = Str.GetAt(currentRaw, p + 1);
                if (p < L - 2) c3 = Str.GetAt(currentRaw, p + 2);

                if (!escaped)
                {
                    if (c1 == '$' &&
                        (p == 0 || !Characters.IsAlpha(Str.GetAt(currentRaw, p - 1))))
                    {
                        // Break off here for real, binary or hexadecimal notation.
                        BreakOffAToken(cStart, p - 1);
                        int x, y;
                        switch (c2)
                        {
                            case '+':
                            case '-':
                                x = p;
                                y = p + 1;
                                while (Str.GetAt(currentRaw, y + 1) == '.' ||
                                    Str.GetAt(currentRaw, y + 1) == 'E' ||
                                    Str.GetAt(currentRaw, y + 1) == 'e' ||
                                    Characters.IsDigit(Str.GetAt(currentRaw, y + 1)))
                                    y++;
                                BreakOffAToken(x, y);
                                p = y;
                                cStart = p + 1;
                                continue;
                            case '$':
                                x = p;
                                y = p + 1;
                                while (Str.GetAt(currentRaw, y + 1) == '0' ||
                                    Str.GetAt(currentRaw, y + 1) == '1')
                                    y++;
                                BreakOffAToken(x, y);
                                p = y;
                                cStart = p + 1;
                                continue;
                            default:
                                x = p;
                                y = p;
                                while (Identchar(Str.GetAt(currentRaw, y + 1)))
                                    y++;
                                BreakOffAToken(x, y);
                                p = y;
                                cStart = p + 1;
                                continue;
                        }
                    }
                    if (c1 == '-')
                    {
                        // Break off here for a negative number: which needs context, since
                        // x-1 is a subtraction.
                        if ((precedingToken is null ||
                            precedingToken.IstType == InterSchemas.OpenRoundIstt ||
                            precedingToken.IstType == InterSchemas.OperatorIstt ||
                            precedingToken.IstType == InterSchemas.DividerIstt) &&
                            cStart == p &&
                            !(abbreviated && precedingToken!.IstType == InterSchemas.InlineIstt))
                        {
                            var dc = p + 1;
                            while (Characters.IsDigit(Str.GetAt(currentRaw, dc))) dc++;
                            if (dc > p + 1)
                            {
                                BreakOffAToken(cStart, p - 1);
                                BreakOffAToken(p, dc - 1);
                                p = dc - 1;
                                cStart = p + 1;
                                continue;
                            }
                        }
                    }

                    // Break off here for operators, taking the longest match.
                    bool monograph = true, digraph = false, trigraph = false;
                    if (Identchar(c1) || c1 == '_' || c1 == '$') monograph = false;
                    if (c1 == 0x00A7) monograph = false;
                    if (c1 == '#' && Characters.IsAlpha(c2)) monograph = false;
                    if (c1 == '_' && Characters.IsAlpha(c2)) monograph = false;
                    if (c1 == '#' && c2 == '#' && Characters.IsAlpha(c3)) monograph = false;
                    if (c1 == '@' && Characters.IsAlpha(c2)) monograph = false;

                    if (c1 == '+' && c2 == '+') digraph = true;
                    if (c1 == '-' && c2 == '-') digraph = true;
                    if (c1 == '>' && c2 == '=') digraph = true;
                    if (c1 == '<' && c2 == '=') digraph = true;
                    if (c1 == '=' && c2 == '=') digraph = true;
                    if (c1 == '-' && c2 == '>') digraph = true;
                    if (c1 == '.' && c2 == '&') digraph = true;
                    if (c1 == '.' && c2 == '#') digraph = true;
                    if (c1 == '~' && c2 == '~') digraph = true;
                    if (c1 == '~' && c2 == '=') digraph = true;
                    if (c1 == '&' && c2 == '&') digraph = true;
                    if (c1 == '|' && c2 == '|') digraph = true;
                    if (c1 == '>' && c2 == '>') digraph = true;
                    if (c1 == ':' && c2 == ':') digraph = true;

                    if (c1 == '-' && c2 == '-' && c3 == '>') trigraph = true;

                    if (trigraph)
                    {
                        BreakOffAToken(cStart, p - 1);
                        BreakOffAToken(p, p + 2);
                        p += 2;
                        cStart = p + 1;
                        continue;
                    }

                    if (digraph)
                    {
                        BreakOffAToken(cStart, p - 1);
                        BreakOffAToken(p, p + 1);
                        p++;
                        cStart = p + 1;
                        continue;
                    }

                    if (monograph)
                    {
                        BreakOffAToken(cStart, p - 1);
                        BreakOffAToken(p, p);
                        cStart = p + 1;
                        continue;
                    }
                }
                if (c1 == 0x00A7) escaped = !escaped;
            }
            if (cStart < L)
                BreakOffAToken(cStart, L - 1);
        }

        // The new token is between character positions x and y inclusive; an empty
        // token is ignored.
        void BreakOffAToken(int x, int y)
        {
            if (y >= x)
            {
                var T = Str.New();
                for (var i = x; i <= y; i++) Streams.PutC(Str.GetAt(currentRaw, i), T);

                var istType = IdentifyThisNewToken(T, out var which, out var whichRw, out var whichNumber,
                    out var whichQuote);

                var n = InterSchemas.NewToken(istType, T, which, whichRw, whichNumber, lineOffset);
                if (sch.Owner.CoreModulePresent && whichQuote >= 0) n.AsQuoted = quotedInames![whichQuote];
                InterSchemas.AddToken(sch, n);
                if (n.IstType != InterSchemas.WhiteSpaceIstt) precedingToken = n;
            }
        }
    }

    private static int IdentifyThisNewToken(TextStream T, out uint which, out int whichRw, out int whichNumber,
        out int whichQuote)
    {
        var istType = InterSchemas.RawIstt;
        which = 0;
        whichRw = 0;
        whichNumber = -1;
        whichQuote = -1;

        if (Str.GetAt(T, 0) == '@') istType = InterSchemas.OpcodeIstt;
        if (Str.GetAt(T, 0) == 0x00A7)
            istType = InterSchemas.IdentifierIstt;
        if (Str.GetAt(T, 0) == '#' && Str.GetAt(T, 1) == '#' &&
            Characters.IsAlpha(Str.GetAt(T, 2)))
        {
            istType = InterSchemas.IdentifierIstt;
            foreach (var ch in Chars(T))
                if (ch != '_' && ch != '#' && !Identchar(ch))
                    istType = InterSchemas.RawIstt;
        }
        if (Str.GetAt(T, 0) == '#' && Characters.IsAlpha(Str.GetAt(T, 1)))
        {
            istType = InterSchemas.IdentifierIstt;
            foreach (var ch in Chars(T))
                if (ch != '_' && ch != '#' && ch != '$' && !Identchar(ch))
                    istType = InterSchemas.RawIstt;
        }
        if (Str.GetAt(T, 0) == '_' && Characters.IsAlpha(Str.GetAt(T, 1)))
        {
            istType = InterSchemas.IdentifierIstt;
            foreach (var ch in Chars(T))
                if (ch != '_' && ch != '#' && !Identchar(ch))
                    istType = InterSchemas.RawIstt;
        }
        if (Characters.IsAlpha(Str.GetAt(T, 0)))
        {
            istType = InterSchemas.IdentifierIstt;
            foreach (var ch in Chars(T))
                if (ch != '_' && !Identchar(ch))
                    istType = InterSchemas.RawIstt;
            if (Str.BeginsWithWideString(T, "QUOTED_INAME_0_")) whichQuote = 0;
            else if (Str.BeginsWithWideString(T, "QUOTED_INAME_1_")) whichQuote = 1;
            if (Str.Eq(T, Str.Literal("I7_string")))
            {
                Str.Clear(T);
                Writers.WriteLiteral(T, "I7_String");
            }
            if (Str.Eq(T, Str.Literal("COMMA_WORD")))
            {
                Str.Clear(T);
                Writers.WriteLiteral(T, "comma_word");
            }
        }
        if (Characters.IsDigit(Str.GetAt(T, 0)))
        {
            istType = InterSchemas.NumberIstt;
            foreach (var ch in Chars(T))
                if (!Characters.IsDigit(ch))
                    istType = InterSchemas.RawIstt;
        }
        if (Str.GetAt(T, 0) == '$')
        {
            istType = InterSchemas.HexNumberIstt;
            var ch = Str.GetAt(T, 1);
            if (ch == '$') istType = InterSchemas.BinNumberIstt;
            if (ch == '+') istType = InterSchemas.RealNumberIstt;
            if (ch == '-') istType = InterSchemas.RealNumberIstt;
        }
        if (Str.GetAt(T, 0) == '-') istType = InterSchemas.NumberIstt;

        if (Str.Eq(T, Str.Literal("false"))) { istType = InterSchemas.NumberIstt; whichNumber = 0; }
        if (Str.Eq(T, Str.Literal("true"))) { istType = InterSchemas.NumberIstt; whichNumber = 1; }
        if (Str.Eq(T, Str.Literal("nothing"))) { istType = InterSchemas.NumberIstt; whichNumber = 0; }

        foreach (var (word, rw) in ReservedWords)
            if (Str.Eq(T, Str.Literal(word))) { istType = InterSchemas.ReservedIstt; whichRw = rw; }

        foreach (var (word, rw) in DirectiveWords)
            if (Str.EqInsensitive(T, Str.Literal(word))) { istType = InterSchemas.DirectiveIstt; whichRw = rw; }

        if (Str.Eq(T, Str.Literal(","))) istType = InterSchemas.CommaIstt;
        if (Str.Eq(T, Str.Literal(":"))) istType = InterSchemas.ColonIstt;
        if (Str.Eq(T, Str.Literal("("))) istType = InterSchemas.OpenRoundIstt;
        if (Str.Eq(T, Str.Literal(")"))) istType = InterSchemas.CloseRoundIstt;
        if (Str.Eq(T, Str.Literal("{"))) istType = InterSchemas.OpenBraceIstt;
        if (Str.Eq(T, Str.Literal("}"))) istType = InterSchemas.CloseBraceIstt;
        if (Str.Eq(T, Str.Literal(";"))) istType = InterSchemas.DividerIstt;

        if (Str.Eq(T, Str.Literal("::"))) istType = InterSchemas.DcolonIstt;

        var x = I6Operators.NotationToBIP(T);
        if (x > 0)
        {
            istType = InterSchemas.OperatorIstt;
            which = x;
        }
        return istType;
    }

    private static readonly (string Word, int Rw)[] ReservedWords =
    [
        ("if", InterSchemas.IfI6rw),
        ("else", InterSchemas.ElseI6rw),
        ("style", InterSchemas.StyleI6rw),
        ("return", InterSchemas.ReturnI6rw),
        ("rtrue", InterSchemas.RtrueI6rw),
        ("rfalse", InterSchemas.RfalseI6rw),
        ("for", InterSchemas.ForI6rw),
        ("objectloop", InterSchemas.ObjectloopI6rw),
        ("while", InterSchemas.WhileI6rw),
        ("do", InterSchemas.DoI6rw),
        ("until", InterSchemas.UntilI6rw),
        ("print", InterSchemas.PrintI6rw),
        ("print_ret", InterSchemas.PrintretI6rw),
        ("new_line", InterSchemas.NewlineI6rw),
        ("give", InterSchemas.GiveI6rw),
        ("move", InterSchemas.MoveI6rw),
        ("remove", InterSchemas.RemoveI6rw),
        ("jump", InterSchemas.JumpI6rw),
        ("switch", InterSchemas.SwitchI6rw),
        ("default", InterSchemas.DefaultI6rw),
        ("font", InterSchemas.FontI6rw),
        ("continue", InterSchemas.ContinueI6rw),
        ("break", InterSchemas.BreakI6rw),
        ("quit", InterSchemas.QuitI6rw),
        ("restore", InterSchemas.RestoreI6rw),
        ("spaces", InterSchemas.SpacesI6rw),
        ("read", InterSchemas.ReadI6rw),
        ("inversion", InterSchemas.InversionI6rw),
    ];

    private static readonly (string Word, int Rw)[] DirectiveWords =
    [
        ("#IFDEF", InterSchemas.IfdefI6rw),
        ("#IFNDEF", InterSchemas.IfndefI6rw),
        ("#IFTRUE", InterSchemas.IftrueI6rw),
        ("#IFFALSE", InterSchemas.IffalseI6rw),
        ("#IFNOT", InterSchemas.IfnotI6rw),
        ("#ENDIF", InterSchemas.EndifI6rw),
        ("#ORIGSOURCE", InterSchemas.OrigsourceI6rw),
    ];

    // ------------------------------------------------------------------------
    // Inform 6's escapes in double-quoted text

    /// <summary>
    /// Converts double-quoted text from I6 notation to Unicode text in which every
    /// character has its literal meaning.
    /// </summary>
    public static void DeEscapeText(TextStream text)
    {
        var raw = Str.New();
        Str.Copy(raw, text);
        Str.Clear(text);
        NormaliseTheWhiteSpace(raw);
        for (var i = 0; i < Str.Len(raw); i++)
        {
            // The Inform 7 notation [unicode N], for a character outside the range
            // allowed by I6.
            if (Str.IncludesAt(raw, i, Str.Literal("[unicode ")))
            {
                var unicodePoint = 0;
                for (var j = i + 9; j < Str.Len(raw); j++)
                {
                    var ch = Str.GetAt(raw, j);
                    if (ch == ']')
                    {
                        unicodePoint = Str.Atoi(raw, i + 9);
                        i = j;
                        break;
                    }
                    if (!Characters.IsDigit(ch)) break;
                }
                if (unicodePoint > 0)
                {
                    Streams.PutC((uint)unicodePoint, text);
                    continue;
                }
            }
            var c = Str.GetAt(raw, i);
            switch (c)
            {
                case '^': Streams.PutC('\n', text); break;
                case '~': Streams.PutC('"', text); break;
                case '@':
                    {
                        var token = Str.New();
                        int skip = 1;
                        bool decimalForm = false, hexadecimal = false;
                        ExtractTheEscapeToken(raw, i, token, ref skip, ref decimalForm, ref hexadecimal);
                        i += skip - 1;
                        if (hexadecimal) ExpandHexadecimalUnicodeValue(text, token);
                        else if (decimalForm) ExpandDecimalZsciiValue(text, token);
                        else ExpandTeXStyleDigraph(text, token);
                        break;
                    }
                default: Streams.PutC(c, text); break;
            }
        }
    }

    // Where a newline occurs inside double-quoted text, all whitespace either side of
    // it is deleted, and the newline replaced by a single space.
    private static void NormaliseTheWhiteSpace(TextStream raw)
    {
        int runStart = -1, runLen = 0;
        var runIncludes = false;
        for (var i = 0; i < Str.Len(raw); i++)
        {
            var c = Str.GetAt(raw, i);
            if (c == ' ' || c == '\t' || c == '\n')
            {
                if (runStart == -1)
                {
                    runStart = i;
                    runLen = 0;
                    runIncludes = false;
                }
                runLen++;
                if (c == '\n') runIncludes = true;
            }
            else
            {
                if (runStart >= 0 && runIncludes)
                {
                    Str.PutAt(raw, runStart, ' ');
                    for (var j = 0; j < runLen - 1; j++)
                        Str.DeleteNthCharacter(raw, runStart + 1);
                    i = runStart;
                }
                runStart = -1;
            }
        }
    }

    // An escape is @{hex}, @@decimal, or @ followed by a two-character digraph; the
    // content goes into token, and skip counts the length of the escape.
    private static void ExtractTheEscapeToken(TextStream raw, int i, TextStream token, ref int skip,
        ref bool decimalForm, ref bool hexadecimal)
    {
        var d = Str.GetAt(raw, i + 1);
        if (d == '{')
        {
            skip++;
            while (Str.GetAt(raw, i + skip) != 0)
            {
                var e = Str.GetAt(raw, i + skip);
                skip++;
                if (e == '}') break;
                Streams.PutC(e, token);
            }
            hexadecimal = true;
        }
        else if (d == '@')
        {
            skip++;
            while (Characters.IsDigit(Str.GetAt(raw, i + skip)))
            {
                var e = Str.GetAt(raw, i + skip);
                skip++;
                Streams.PutC(e, token);
            }
            decimalForm = true;
        }
        else
        {
            Streams.PutC(d, token);
            Streams.PutC(Str.GetAt(raw, i + 2), token);
            skip += 2;
        }
    }

    private static void ExpandHexadecimalUnicodeValue(TextStream text, TextStream token)
    {
        var N = 0;
        foreach (var c in Chars(token))
        {
            var D = HexVal(c);
            if (D == -1)
            {
                N = -1;
                break;
            }
            N = unchecked(16 * N + D);
        }
        if (N == -1)
        {
            Writers.WriteLiteral(text, "?ERROR<");
            AppendText(text, token);
            Writers.WriteLiteral(text, ">");
        }
        else Streams.PutC((uint)N, text);
    }

    // Decimal notation uses the ZSCII character set, not Unicode: see "Table 2B: Higher
    // ZSCII Character Set" in the DM4.
    private static void ExpandDecimalZsciiValue(TextStream text, TextStream token)
    {
        var N = Str.Atoi(token, 0);
        if (N > 0 && N < 128) Streams.PutC((uint)N, text);
        else
        {
            uint u = N switch
            {
                155 => 0xE4, // a-diarhesis
                156 => 0xF6, // o-diarhesis
                157 => 0xFC, // u-diarhesis
                158 => 0xC4, // A-diarhesis
                159 => 0xD6, // O-diarhesis
                160 => 0xDC, // U-diarhesis
                161 => 0xDF, // sharp s
                162 => 0xBB, // close double-angle quotation mark
                163 => 0xAB, // open double-angle quotation mark
                164 => 0xEB, // e-diarhesis
                165 => 0xEF, // i-diarhesis
                166 => 0xFF, // y-diarhesis
                167 => 0xCB, // E-diarhesis
                168 => 0xCF, // I-diarhesis
                169 => 0xE1, // a-acute
                170 => 0xE9, // e-acute
                171 => 0xED, // i-acute
                172 => 0xF3, // o-acute
                173 => 0xFA, // u-acute
                174 => 0xFD, // y-acute
                175 => 0xC1, // A-acute
                176 => 0xC9, // E-acute
                177 => 0xCD, // I-acute
                178 => 0xD3, // O-acute
                179 => 0xDA, // U-acute
                180 => 0xDD, // Y-acute
                181 => 0xE0, // a-grave
                182 => 0xE8, // e-grave
                183 => 0xEC, // i-grave
                184 => 0xF2, // o-grave
                185 => 0xF9, // u-grave
                186 => 0xC0, // A-grave
                187 => 0xC8, // E-grave
                188 => 0xCC, // I-grave
                189 => 0xD2, // O-grave
                190 => 0xD9, // U-grave
                191 => 0xE2, // a-circumflex
                192 => 0xEA, // e-circumflex
                193 => 0xEE, // i-circumflex
                194 => 0xF4, // o-circumflex
                195 => 0xFB, // u-circumflex
                196 => 0xC2, // A-circumflex
                197 => 0xCA, // E-circumflex
                198 => 0xCE, // I-circumflex
                199 => 0xD4, // O-circumflex
                200 => 0xDB, // U-circumflex
                201 => 0xE6, // a-ring
                202 => 0xC6, // A-ring
                203 => 0xF8, // o-stroke
                204 => 0xD8, // O-stroke
                205 => 0xE3, // a-tilde
                206 => 0xF1, // n-tilde
                207 => 0xF5, // o-tilde
                208 => 0xC3, // A-tilde
                209 => 0xD1, // N-tilde
                210 => 0xD5, // O-tilde
                211 => 0xE6, // ae
                212 => 0xC6, // AE
                213 => 0xE7, // c-cedilla
                214 => 0xC7, // C-cedilla
                215 => 0xFE, // thorn
                216 => 0xF0, // eth
                217 => 0xDE, // Thorn
                218 => 0xD0, // Eth
                219 => 0xA3, // pound sterling sign
                220 => 0x153, // oe
                221 => 0x152, // OE
                222 => 0xA1, // inverted !
                223 => 0xBF, // inverted ?
                _ => 0,
            };
            if (u != 0) Streams.PutC(u, text);
            else UnknownStringToken(text, token);
        }
    }

    // The digraphs, such as @'a for an a-acute or @ss for a German sharp s; see the DM4.
    private static void ExpandTeXStyleDigraph(TextStream text, TextStream token)
    {
        var c = Str.GetAt(token, 0);
        var d = Str.GetAt(token, 1);
        uint u;
        switch (c)
        {
            case '\'': // acute accents
                u = d switch
                {
                    'a' => 0xE1,
                    'e' => 0xE9,
                    'i' => 0xED,
                    'o' => 0xF3,
                    'u' => 0xFA,
                    'y' => 0xFD,
                    'A' => 0xC1,
                    'E' => 0xC9,
                    'I' => 0xCD,
                    'O' => 0xD3,
                    'U' => 0xDA,
                    'Y' => 0xDD,
                    _ => 0,
                };
                break;
            case '`': // grave accents
                u = d switch
                {
                    'a' => 0xE0,
                    'e' => 0xE8,
                    'i' => 0xEC,
                    'o' => 0xF2,
                    'u' => 0xF9,
                    'A' => 0xC0,
                    'E' => 0xC8,
                    'I' => 0xCC,
                    'O' => 0xD2,
                    'U' => 0xD9,
                    _ => 0,
                };
                break;
            case '^': // circumflex accents
                u = d switch
                {
                    'a' => 0xE2,
                    'e' => 0xEA,
                    'i' => 0xEE,
                    'o' => 0xF4,
                    'u' => 0xFB,
                    'A' => 0xC2,
                    'E' => 0xCA,
                    'I' => 0xCE,
                    'O' => 0xD4,
                    'U' => 0xDB,
                    _ => 0,
                };
                break;
            case ':': // diarhesis accents, that is, umlauts
                u = d switch
                {
                    'a' => 0xE4,
                    'e' => 0xEB,
                    'i' => 0xEF,
                    'o' => 0xF6,
                    'u' => 0xFC,
                    'y' => 0xFF,
                    'A' => 0xC4,
                    'E' => 0xCB,
                    'I' => 0xCF,
                    'O' => 0xD6,
                    'U' => 0xDC,
                    'Y' => 0x0178,
                    _ => 0,
                };
                break;
            case '~': // tilde accents
                u = d switch
                {
                    'a' => 0xE3,
                    'n' => 0xF1,
                    'o' => 0xF5,
                    'A' => 0xC3,
                    'N' => 0xD1,
                    'O' => 0xD5,
                    _ => 0,
                };
                break;
            case ',':
            case 'c': // cedilla (a misprint in the DM4 means both are said to work)
                u = d switch { 'c' => 0xE7, 'C' => 0xC7, _ => 0 };
                break;
            case '\\':
            case '/': // the Scandinavian slash thing
                u = d switch { 'o' => 0xF8, 'O' => 0xD8, _ => 0 };
                break;
            case 'a': u = d == 'e' ? 0xE6u : 0; break; // joined ae
            case 'A': u = d == 'E' ? 0xC6u : 0; break; // joined AE
            case 'e': u = d == 't' ? 0xF0u : 0; break; // lower-case Icelandic eth
            case 'E': u = d == 't' ? 0xD0u : 0; break; // capital Icelandic eth
            case 't': u = d == 'h' ? 0xFEu : 0; break; // lower-case thorn
            case 'T': u = d == 'h' ? 0xCEu : 0; break; // capital thorn (sic)
            case 'L': u = d == 'L' ? 0xA3u : 0; break; // pound sign
            case '!': u = d == '!' ? 0xA1u : 0; break; // inverted Spanish exclamation mark
            case '?': u = d == '?' ? 0xBFu : 0; break; // inverted Spanish question mark
            case '<': u = d == '<' ? 0xABu : 0; break; // double-angle open quotation mark
            case '>': u = d == '>' ? 0xBBu : 0; break; // double-angle close quotation mark
            case 's': u = d == 's' ? 0xDFu : 0; break; // German sharp s
            case 'o': // joined oe and ring accent A
                u = d switch { 'a' => 0xE5, 'A' => 0xC5, 'e' => 0x153, _ => 0 };
                break;
            case 'O': u = d == 'E' ? 0x152u : 0; break; // joined OE
            default:
                Writers.WriteLiteral(text, "TOKEN<");
                AppendText(text, token);
                Writers.WriteLiteral(text, ">");
                return;
        }
        if (u != 0) Streams.PutC(u, text);
        else UnknownStringToken(text, token);
    }

    private static void UnknownStringToken(TextStream text, TextStream token)
    {
        Streams.PutC('@', text);
        AppendText(text, token);
    }

    private static void AppendText(TextStream text, TextStream token)
    {
        foreach (var c in Chars(token)) Streams.PutC(c, text);
    }

    public static int HexVal(uint c)
    {
        if (c >= '0' && c <= '9') return (int)(c - '0');
        if (c >= 'a' && c <= 'f') return (int)(c - 'a' + 10);
        if (c >= 'A' && c <= 'F') return (int)(c - 'A' + 10);
        return -1;
    }

    /// <summary>
    /// The same for single-quoted text: a character literal if it holds one character
    /// and no <c>//</c> marker, and otherwise a dictionary literal, in which <c>^</c>
    /// escapes a single quotation mark.
    /// </summary>
    public static void DeEscapeSqText(TextStream text)
    {
        var raw = Str.New();
        Str.Copy(raw, text);
        Str.Clear(text);
        var isDictionaryWord = false;

        var charCount = 0;
        for (var i = 0; i < Str.Len(raw); i++)
        {
            if (Str.GetAt(raw, i) == '/' && Str.GetAt(raw, i + 1) == '/')
            {
                isDictionaryWord = true;
                break;
            }
            charCount++;
            if (Str.GetAt(raw, i) == '@')
            {
                var token = Str.New();
                int skip = 1;
                bool decimalForm = false, hexadecimal = false;
                ExtractTheEscapeToken(raw, i, token, ref skip, ref decimalForm, ref hexadecimal);
                i += skip - 1;
            }
        }
        if (charCount > 1) isDictionaryWord = true;

        for (var i = 0; i < Str.Len(raw); i++)
        {
            var c = Str.GetAt(raw, i);
            if (c == '/' && Str.GetAt(raw, i + 1) == '/')
            {
                // Past this point escape characters do not apply.
                while (i < Str.Len(raw))
                {
                    Streams.PutC(Str.GetAt(raw, i), text);
                    i++;
                }
                break;
            }
            if (c == '@')
            {
                var token = Str.New();
                int skip = 1;
                bool decimalForm = false, hexadecimal = false;
                ExtractTheEscapeToken(raw, i, token, ref skip, ref decimalForm, ref hexadecimal);
                if (hexadecimal) ExpandHexadecimalUnicodeValue(text, token);
                else if (decimalForm) ExpandDecimalZsciiValue(text, token);
                else ExpandTeXStyleDigraph(text, token);
                i += skip - 1;
            }
            else
            {
                if (c == '^' && isDictionaryWord) Streams.PutC('\'', text);
                else Streams.PutC(c, text);
            }
        }
    }

    /// <summary>The characters of a text, as upstream's <c>LOOP_THROUGH_TEXT</c> visits them.</summary>
    private static IEnumerable<uint> Chars(TextStream? T)
    {
        for (var i = 0; i < Str.Len(T); i++) yield return Str.GetAt(T, i);
    }

    /// <summary>Valid identifier characters.</summary>
    public static bool Identchar(uint c) => Characters.IsAlnum(c) || c == '`';
}
