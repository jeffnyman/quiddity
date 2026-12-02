// Ported from inweb, literate module: Chapter 3/The Painter.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>
/// The painter's state between calls (upstream's globals <c>colouring_state</c> and
/// <c>painter_count</c>), so that a long text can be coloured a line at a time.
/// </summary>
public sealed class PainterState(FoundationModule f)
{
    public FoundationModule Foundation { get; } = f;

    public uint ColouringState = Painter.PlainColour;
    public int PainterCount = 1;
}

/// <summary>A simple syntax-colouring engine (upstream's <c>Painter::</c>).</summary>
public static partial class Painter
{
    public const int UnspacedRulePrefix = 2;
    public const int SpacedRulePrefix = 3;
    public const int OptionallySpacedRulePrefix = 4;
    public const int UnspacedRuleSuffix = 5;
    public const int SpacedRuleSuffix = 6;
    public const int OptionallySpacedRuleSuffix = 7;

    public static void ResetSyntaxColouring(PainterState state, ProgrammingLanguage? pl)
    {
        state.ColouringState = PlainColour;
        state.PainterCount = 1;
    }

    public static TextStream? ColourClassname(ProgrammingLanguage? pl, uint col)
    {
        switch (col)
        {
            case DefinitionColour: return Str.Literal("definition-syntax");
            case FunctionColour: return Str.Literal("function-syntax");
            case ReservedColour: return Str.Literal("reserved-syntax");
            case ElementColour: return Str.Literal("element-syntax");
            case IdentifierColour: return Str.Literal("identifier-syntax");
            case TypeColour: return Str.Literal("type-syntax");
            case CharacterColour: return Str.Literal("character-syntax");
            case ConstantColour: return Str.Literal("constant-syntax");
            case StringColour: return Str.Literal("string-syntax");
            case PlainColour: return Str.Literal("plain-syntax");
            case ExtractColour: return Str.Literal("extract-syntax");
            case CommentColour: return Str.Literal("comment-syntax");
        }
        if (pl is not null)
            foreach (var ecc in pl.CustomColours)
                if (col == ecc.Value)
                    return ColourClassname(pl, ecc.LikeThis);
        return null;
    }

    public static uint Flatten(ProgrammingLanguage pl, uint col)
    {
        switch (col)
        {
            case DefinitionColour:
            case FunctionColour:
            case ReservedColour:
            case ElementColour:
            case IdentifierColour:
            case CharacterColour:
            case ConstantColour:
            case StringColour:
            case PlainColour:
            case ExtractColour:
            case CommentColour:
            case NewlineColour:
            case UnquotedColour:
            case TypeColour:
            case NotAColour:
                return col;
        }
        foreach (var ecc in pl.CustomColours)
            if (col == ecc.Value)
                return Flatten(pl, ecc.LikeThis);
        return NotAColour;
    }

    /// <summary>
    /// Colours <paramref name="matter"/>, writing one colour per character into
    /// <paramref name="colouring"/>, which must already be at least as long. Returns false,
    /// as upstream always does.
    /// </summary>
    public static bool SyntaxColour(PainterState state, ProgrammingLanguage pl, HashTable? ht, TextStream? matter,
        TextStream colouring, bool withComments, bool flatten)
    {
        int from = 0, to = Str.Len(matter) - 1;
        if (withComments)
        {
            var partBeforeComment = Str.New();
            var partWithinComment = Str.New();
            var found = LanguageMethods.ParseComment(pl, matter, partBeforeComment, partWithinComment);
            if (found)
            {
                var n = Str.Len(matter);
                for (var i = Str.Len(partBeforeComment); i < n; i++)
                    Str.PutAt(colouring, i, CommentColour);
                from = 0;
                to = Str.Len(partBeforeComment);
            }
        }
        SyntaxColourInner(state, pl, ht, matter, colouring, from, to);
        if (flatten)
            for (var i = 0; i < Str.Len(colouring); i++)
                Str.PutAt(colouring, i, Flatten(pl, Str.GetAt(colouring, i)));
        return false;
    }

    public static void SyntaxColourInner(PainterState state, ProgrammingLanguage pl, HashTable? ht, TextStream? matter,
        TextStream colouring, int from, int to)
    {
        SpotIdentifiersAndLiterals(state, pl, matter, colouring, from, to);
        SpotNumericalConstants(pl, matter, colouring, from, to);
        if (pl.Program is not null)
            Execute(state, ht, pl.Program, matter, colouring, from, to, state.PainterCount++);
    }

    private static void SpotIdentifiersAndLiterals(PainterState state, ProgrammingLanguage pl, TextStream? matter,
        TextStream colouring, int from, int to)
    {
        var squote = Str.GetFirstChar(pl.CharacterLiteral);
        var squoteEscape = Str.GetFirstChar(pl.CharacterLiteralEscape);
        var dquote = Str.GetFirstChar(pl.StringLiteral);
        var dquoteEscape = Str.GetFirstChar(pl.StringLiteralEscape);
        for (var i = from; i <= to; i++)
        {
            var skip = NotAColour;
            long oneOff = -1, willBe = -1;
            var glob = 1;
            switch (state.ColouringState)
            {
                case PlainColour:
                    {
                        var c = Str.GetAt(matter, i);
                        if (c == dquote)
                        {
                            state.ColouringState = StringColour;
                            break;
                        }
                        if (c == squote)
                        {
                            state.ColouringState = CharacterColour;
                            break;
                        }
                        if (Str.IncludesAt(matter, i, pl.MultilineCommentOpen))
                        {
                            oneOff = CommentColour;
                            willBe = CommentColour;
                            glob = Str.Len(pl.MultilineCommentOpen);
                        }
                        else if (Str.IncludesAt(matter, i, pl.LineComment))
                        {
                            oneOff = CommentColour;
                            willBe = PlainColour;
                            glob = Str.Len(matter) - i;
                        }
                        else if (IdentifierAt(pl, matter, colouring, i))
                        {
                            oneOff = IdentifierColour;
                        }
                        break;
                    }
                case CommentColour:
                    if (Str.IncludesAt(matter, i, pl.MultilineCommentClose))
                    {
                        oneOff = CommentColour;
                        willBe = PlainColour;
                        glob = Str.Len(pl.MultilineCommentClose);
                    }
                    break;
                case CharacterColour:
                    {
                        var c = Str.GetAt(matter, i);
                        if (c == squote) willBe = PlainColour;
                        if (c == squoteEscape) skip = CharacterColour;
                        break;
                    }
                case StringColour:
                    {
                        var c = Str.GetAt(matter, i);
                        if (c == dquote) willBe = PlainColour;
                        if (c == dquoteEscape) skip = StringColour;
                        break;
                    }
            }
            for (var j = 0; j < glob; j++)
            {
                if (oneOff >= 0) Str.PutAt(colouring, i + j, (uint)oneOff);
                else Str.PutAt(colouring, i + j, state.ColouringState);
            }
            i += glob - 1;
            if (willBe >= 0) state.ColouringState = (uint)willBe;
            if ((skip != NotAColour) && (i < to))
            {
                i++;
                Str.PutAt(colouring, i, skip);
            }
        }
    }

    private static void SpotNumericalConstants(ProgrammingLanguage pl, TextStream? matter, TextStream colouring, int from, int to)
    {
        int numberBase = -1, contiguous = 0;
        bool decPossible = true, pastExp = false, minusAllowed = true;
        for (var i = from; i <= to; i++)
        {
            if ((Str.GetAt(colouring, i) == PlainColour) || (Str.GetAt(colouring, i) == IdentifierColour))
            {
                var c = Str.GetAt(matter, i);
                if (Str.IncludesAt(matter, i, pl.BinaryLiteralPrefix))
                {
                    numberBase = 2;
                    for (var j = 0; j < Str.Len(pl.BinaryLiteralPrefix); j++) Str.PutAt(colouring, i + j, ConstantColour);
                    decPossible = true;
                    contiguous++;
                    i += Str.Len(pl.BinaryLiteralPrefix) - 1;
                    continue;
                }
                if (Str.IncludesAt(matter, i, pl.OctalLiteralPrefix))
                {
                    numberBase = 8;
                    for (var j = 0; j < Str.Len(pl.OctalLiteralPrefix); j++) Str.PutAt(colouring, i + j, ConstantColour);
                    decPossible = true;
                    contiguous++;
                    i += Str.Len(pl.OctalLiteralPrefix) - 1;
                    continue;
                }
                if (Str.IncludesAt(matter, i, pl.HexadecimalLiteralPrefix))
                {
                    numberBase = 16;
                    for (var j = 0; j < Str.Len(pl.HexadecimalLiteralPrefix); j++) Str.PutAt(colouring, i + j, ConstantColour);
                    decPossible = true;
                    contiguous++;
                    i += Str.Len(pl.HexadecimalLiteralPrefix) - 1;
                    continue;
                }
                if (Str.IncludesAt(matter, i, pl.NegativeLiteralPrefix) &&
                    (((numberBase == -1) && decPossible) || (pastExp && minusAllowed)))
                {
                    numberBase = 10;
                    contiguous++;
                    for (var j = 0; j < Str.Len(pl.NegativeLiteralPrefix); j++) Str.PutAt(colouring, i + j, ConstantColour);
                    i += Str.Len(pl.NegativeLiteralPrefix) - 1;
                    minusAllowed = false;
                    continue;
                }
                if (Str.IncludesAt(matter, i, pl.DecimalPointInfix) && (numberBase == 10) && (contiguous > 0))
                {
                    contiguous++;
                    for (var j = 0; j < Str.Len(pl.DecimalPointInfix); j++) Str.PutAt(colouring, i + j, ConstantColour);
                    i += Str.Len(pl.DecimalPointInfix) - 1;
                    continue;
                }
                if (Str.IncludesAt(matter, i, pl.ExponentInfix) && (numberBase == 10) && (contiguous > 0) && (pastExp == false))
                {
                    contiguous++;
                    for (var j = 0; j < Str.Len(pl.ExponentInfix); j++) Str.PutAt(colouring, i + j, ConstantColour);
                    i += Str.Len(pl.ExponentInfix) - 1;
                    pastExp = true;
                    minusAllowed = true;
                    continue;
                }
                var pass = false;
                switch (numberBase)
                {
                    case -1:
                        if (decPossible && Characters.IsDigit(c))
                        {
                            numberBase = 10;
                            pass = true;
                        }
                        break;
                    case 2:
                        if ((c == '0') || (c == '1')) pass = true;
                        break;
                    case 8:
                        if (Characters.IsDigit(c) && (c != '8') && (c != '9')) pass = true;
                        break;
                    case 10:
                        if (Characters.IsDigit(c)) pass = true;
                        break;
                    case 16:
                        if (Characters.IsDigit(c)) pass = true;
                        var d = Characters.ToLower(c);
                        if ((d == 'a') || (d == 'b') || (d == 'c') || (d == 'd') || (d == 'e') || (d == 'f')) pass = true;
                        break;
                }
                if (pass)
                {
                    Str.PutAt(colouring, i, ConstantColour);
                    contiguous++;
                }
                else
                {
                    decPossible = Characters.IsWhitespace(c);
                    numberBase = -1;
                    contiguous = 0;
                    pastExp = false;
                    minusAllowed = true;
                }
            }
        }
    }

    /// <summary>
    /// Whether an identifier character is at position <paramref name="i"/>. As upstream, the test
    /// meant to stop an identifier beginning straight after a digit looks at the character itself,
    /// not the one before it.
    /// </summary>
    public static bool IdentifierAt(ProgrammingLanguage pl, TextStream? matter, TextStream colouring, int i)
    {
        var c = Str.GetAt(matter, i);
        if ((i > 0) && (Str.GetAt(colouring, i - 1) == IdentifierColour))
        {
            if ((c == '_') || ((c >= 'A') && (c <= 'Z')) || ((c >= 'a') && (c <= 'z')) || ((c >= '0') && (c <= '9'))) return true;
            if ((c == ':') && pl.SupportsNamespaces) return true;
        }
        else
        {
            uint d = 0;
            if (i > 0) d = Str.GetAt(matter, i);
            if ((d >= '0') && (d <= '9')) return false;
            if ((c == '_') || ((c >= 'A') && (c <= 'Z')) || ((c >= 'a') && (c <= 'z'))) return true;
        }
        return false;
    }

    public static void Execute(PainterState state, HashTable? ht, ColouringLanguageBlock? block, TextStream? matter,
        TextStream colouring, int from, int to, int n)
    {
        if (block is null) throw new InternalErrorException("no block");
        var colouringAtStart = Str.New();
        Str.Copy(colouringAtStart, colouring);
        foreach (var rule in block.Rules)
        {
            switch (block.Run)
            {
                case Languages.WholeLineCruleRun:
                    ExecuteRule(state, ht, rule, matter, colouring, from, to, (n == 0) ? 1 : n);
                    break;
                case Languages.CharactersCruleRun:
                    for (var i = from; i <= to; i++)
                        ExecuteRule(state, ht, rule, matter, colouring, i, i, i - from + 1);
                    break;
                case Languages.CharactersInCruleRun:
                    for (int count = 1, i = from; i <= to; i++)
                        for (var j = 0; j < Str.Len(block.CharSet); j++)
                            if (Str.GetAt(matter, i) == Str.GetAt(block.CharSet, j))
                            {
                                ExecuteRule(state, ht, rule, matter, colouring, i, i, count++);
                                break;
                            }
                    break;
                case Languages.InstancesCruleRun:
                    {
                        var l = Str.Len(block.RunInstance) - 1;
                        if (l >= 0)
                            for (int count = 1, i = from; i <= to - l; i++)
                                if (Str.IncludesAt(matter, i, block.RunInstance))
                                {
                                    ExecuteRule(state, ht, rule, matter, colouring, i, i + l, count++);
                                    i += l;
                                }
                        break;
                    }
                case Languages.MatchesCruleRun:
                    for (int count = 1, i = from; i <= to; i++)
                    {
                        var l = Languages.MatchRegexpSetFrom(block.Mr, matter, block.MatchRegexpText, i);
                        if (l > 0)
                        {
                            ExecuteRule(state, ht, rule, matter, colouring, i, i + l - 1, count++);
                            i += l - 1;
                        }
                    }
                    break;
                case Languages.BracketsCruleRun:
                    for (var i = 0; i < MatchResults.MaxBracketedSubexpressions; i++)
                        if (block.Mr.Exp[i] is not null)
                            Str.Clear(block.Mr.Exp[i]);
                    if (Languages.MatchRegexpSet(block.Mr, matter, block.MatchRegexpText))
                        for (int count = 1, i = 0; i < MatchResults.MaxBracketedSubexpressions; i++)
                            if (block.Mr.ExpAt[i] >= 0)
                                ExecuteRule(state, ht, rule, matter, colouring,
                                    block.Mr.ExpAt[i], block.Mr.ExpAt[i] + Str.Len(block.Mr.Exp[i]) - 1, count++);
                    break;
                default:
                    {
                        int identFrom = -1, count = 1;
                        for (var i = from; i <= to; i++)
                        {
                            var col = (int)Str.GetAt(colouringAtStart, i);
                            if ((col == block.Run) ||
                                ((block.Run == UnquotedColour) && (col != StringColour) && (col != CharacterColour)))
                            {
                                if (identFrom == -1) identFrom = i;
                            }
                            else
                            {
                                if (identFrom >= 0)
                                    ExecuteRule(state, ht, rule, matter, colouring, identFrom, i - 1, count++);
                                identFrom = -1;
                            }
                        }
                        if (identFrom >= 0)
                            ExecuteRule(state, ht, rule, matter, colouring, identFrom, to, count++);
                        break;
                    }
            }
        }
    }

    public static void ExecuteRule(PainterState state, HashTable? ht, ColouringRule rule, TextStream? matter,
        TextStream colouring, int from, int to, int n)
    {
        if (Satisfies(ht, rule, matter, colouring, from, to, n) == rule.Sense)
            Follow(state, ht, rule, matter, colouring, from, to);
    }

    public static bool Satisfies(HashTable? ht, ColouringRule rule, TextStream? matter, TextStream colouring,
        int from, int to, int n)
    {
        if (rule.Number > 0)
        {
            if (rule.NumberOf > 0)
            {
                if (rule.Number != ((n - 1) % rule.NumberOf) + 1) return false;
            }
            else
            {
                if (rule.Number != n) return false;
            }
        }
        else if (Languages.NonemptyRegexpSet(rule.MatchRegexpText))
        {
            var t = Str.New();
            for (var j = from; j <= to; j++) Streams.PutC(Str.GetAt(matter, j), t);
            if (Languages.MatchRegexpSet(rule.Mr, t, rule.MatchRegexpText) == false) return false;
        }
        else if (Str.Len(rule.MatchText) > 0)
        {
            if ((rule.MatchPrefix == UnspacedRulePrefix) || (rule.MatchPrefix == SpacedRulePrefix) ||
                (rule.MatchPrefix == OptionallySpacedRulePrefix))
            {
                var pos = from;
                if (rule.MatchPrefix != UnspacedRulePrefix)
                {
                    while ((pos > 0) && Characters.IsWhitespace(Str.GetAt(rule.MatchText, pos - 1))) pos--;
                    if ((rule.MatchPrefix == SpacedRulePrefix) && (pos == from)) return false;
                }
                if (Str.IncludesAt(matter, pos - Str.Len(rule.MatchText), rule.MatchText) == false) return false;
                rule.FixPosition = pos - Str.Len(rule.MatchText);
            }
            else if ((rule.MatchPrefix == UnspacedRuleSuffix) || (rule.MatchPrefix == SpacedRuleSuffix) ||
                (rule.MatchPrefix == OptionallySpacedRuleSuffix))
            {
                var pos = to + 1;
                if (rule.MatchPrefix != UnspacedRuleSuffix)
                {
                    while ((pos < Str.Len(rule.MatchText)) && Characters.IsWhitespace(Str.GetAt(rule.MatchText, pos))) pos++;
                    if ((rule.MatchPrefix == SpacedRuleSuffix) && (pos == from)) return false;
                }
                if (Str.IncludesAt(matter, pos, rule.MatchText) == false) return false;
                rule.FixPosition = pos;
            }
            else
            {
                if (Str.Len(rule.MatchText) != to - from + 1) return false;
                for (var i = from; i <= to; i++)
                    if (Str.GetAt(matter, i) != Str.GetAt(rule.MatchText, i - from))
                        return false;
            }
        }
        else if (rule.MatchKeywordOfColour != NotAColour)
        {
            var id = Str.New();
            Str.Substr(id, Str.At(matter, from), Str.At(matter, to + 1));
            if (ReservedWords.IsReservedWord(ht, id, (int)rule.MatchKeywordOfColour) == false) return false;
        }
        else if (rule.MatchColour != NotAColour)
        {
            for (var i = from; i <= to; i++)
                if (Str.GetAt(colouring, i) != rule.MatchColour)
                    return false;
        }
        return true;
    }

    public static void Follow(PainterState state, HashTable? ht, ColouringRule rule, TextStream? matter, TextStream colouring,
        int from, int to)
    {
        if (rule.ExecuteBlock is not null)
        {
            Execute(state, ht, rule.ExecuteBlock, matter, colouring, from, to, 0);
        }
        else if (rule.Debug)
        {
            var f = state.Foundation;
            f.WriteTo(f.StdOut, "[%d, %d] text: ", from, to);
            for (var i = from; i <= to; i++) Streams.PutC(Str.GetAt(matter, i), f.StdOut);
            f.WriteTo(f.StdOut, "\n[%d, %d] cols: ", from, to);
            for (var i = from; i <= to; i++) Streams.PutC(Str.GetAt(colouring, i), f.StdOut);
            f.WriteTo(f.StdOut, "\n");
        }
        else
        {
            if (rule.SetToColour != NotAColour)
                for (var i = from; i <= to; i++)
                    Str.PutAt(colouring, i, rule.SetToColour);
            if (rule.SetPrefixToColour != NotAColour)
                for (var i = rule.FixPosition; i < rule.FixPosition + Str.Len(rule.MatchText); i++)
                    Str.PutAt(colouring, i, rule.SetPrefixToColour);
        }
    }

    /// <summary>
    /// Splits off a comment from a line of code (upstream's <c>Painter::parse_comment</c>, the
    /// fallback method for parsing comments). As upstream, any character inside a literal
    /// returns to unquoted mode, so quoted matter is only ever one character long.
    /// </summary>
    public static int ParseComment(ProgrammingLanguage pl, TextStream? line, TextStream partBeforeComment, TextStream partWithinComment)
    {
        int qMode = 0, cMode = 0, cPosition = -1, cEnd = -1;
        var nonWhiteSpace = false;
        for (var i = 0; i < Str.Len(line); i++)
        {
            var c = Str.GetAt(line, i);
            switch (cMode)
            {
                case 0:
                    switch (qMode)
                    {
                        case 0:
                            if (!Characters.IsWhitespace(c)) nonWhiteSpace = true;
                            if (c == Str.GetFirstChar(pl.StringLiteral)) qMode = 2;
                            else if (c == Str.GetFirstChar(pl.CharacterLiteral)) qMode = 1;
                            else if (Str.IncludesAt(line, i, pl.MultilineCommentOpen))
                            {
                                cMode = 2;
                                cPosition = i;
                                nonWhiteSpace = false;
                                i += Str.Len(pl.MultilineCommentOpen) - 1;
                            }
                            else if (Str.IncludesAt(line, i, pl.LineComment))
                            {
                                cMode = 1;
                                cPosition = i;
                                cEnd = Str.Len(line);
                                nonWhiteSpace = false;
                                i += Str.Len(pl.LineComment) - 1;
                            }
                            else if (Str.IncludesAt(line, i, pl.WholeLineComment))
                            {
                                var materialExists = false;
                                for (var j = 0; j < i; j++)
                                    if (!Characters.IsWhitespace(Str.GetAt(line, j)))
                                        materialExists = true;
                                if (materialExists == false)
                                {
                                    cMode = 1;
                                    cPosition = i;
                                    cEnd = Str.Len(line);
                                    nonWhiteSpace = false;
                                    i += Str.Len(pl.WholeLineComment) - 1;
                                }
                            }
                            break;
                        case 1:
                            if (!Characters.IsWhitespace(c)) nonWhiteSpace = true;
                            if (c == Str.GetFirstChar(pl.CharacterLiteralEscape)) i += 1;
                            qMode = 0;
                            break;
                        case 2:
                            if (!Characters.IsWhitespace(c)) nonWhiteSpace = true;
                            if (c == Str.GetFirstChar(pl.StringLiteralEscape)) i += 1;
                            qMode = 0;
                            break;
                    }
                    break;
                case 1:
                    break;
                case 2:
                    if (Str.IncludesAt(line, i, pl.MultilineCommentClose))
                    {
                        cMode = 0;
                        cEnd = i;
                        i += Str.Len(pl.MultilineCommentClose) - 1;
                    }
                    break;
            }
        }
        if (cMode == 2) cEnd = Str.Len(line);
        if ((cPosition >= 0) && (nonWhiteSpace == false))
        {
            Str.Clear(partBeforeComment);
            for (var i = 0; i < cPosition; i++) Streams.PutC(Str.GetAt(line, i), partBeforeComment);
            Str.Clear(partWithinComment);
            for (var i = cPosition + 2; i < cEnd; i++) Streams.PutC(Str.GetAt(line, i), partWithinComment);
            Str.TrimWhiteSpaceAtEnd(partWithinComment);
            return 1;
        }
        return 0;
    }
}
