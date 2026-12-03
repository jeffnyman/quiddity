// Ported from Inform 7, values module: Chapter 3/Transcoding Text.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesModule
{
    public const int CtCapitalise = 1; // CT_CAPITALISE
    public const int CtExpandApostrophes = 2; // CT_EXPAND_APOSTROPHES
    public const int CtRecogniseApostropheSubstitution = 4; // CT_RECOGNISE_APOSTROPHE_SUBSTITUTION
    public const int CtRecogniseUnicodeSubstitution = 8; // CT_RECOGNISE_UNICODE_SUBSTITUTION
    public const int CtDequote = 16; // CT_DEQUOTE
    public const int CtForArray = 32; // CT_FOR_ARRAY
    public const int CtBoxQuotation = 64; // CT_BOX_QUOTATION
    public const int CtRaw = 128; // CT_RAW
    public const int CtI6 = 256; // CT_I6
    public const int CtExpandApostrophesRawly = 512; // CT_EXPAND_APOSTROPHES_RAWLY
    public const int MaxUnisubLength = 128; // MAX_UNISUB_LENGTH
}

public static partial class TranscodeText
{
    private static void Put(TextStream? OUT, uint c) => Streams.PutC(c, OUT);

    private static void Write(TextStream? OUT, string s)
    {
        foreach (var ch in s) Streams.PutC(ch, OUT);
    }

    public static void FromWideString(CompilerModule cm, TextStream? OUT, WideText p, int options)
    {
        int i, from = 0, to = Wide.Len(p.AsSpan());
        var escDigit = false;
        if ((options & ValuesModule.CtDequote) != 0 && p[0] == '"' && p[to - 1] == '"')
        {
            from++; to--;
        }
        if ((options & ValuesModule.CtRaw) != 0)
        {
            for (i = from; i < to; i++)
            {
                if (i == from && (options & ValuesModule.CtCapitalise) != 0)
                    Put(OUT, Characters.ToUpper(p[i]));
                else
                    Put(OUT, p[i]);
            }
        }
        else
        {
            for (i = from; i < to; i++)
            {
                switch (p[i])
                {
                    case '\n':
                        if ((options & ValuesModule.CtBoxQuotation) != 0) Write(OUT, "\n");
                        else Write(OUT, " ");
                        break;
                    case '\t':
                        if ((options & ValuesModule.CtBoxQuotation) != 0) Write(OUT, "\n");
                        else Write(OUT, " ");
                        break;
                    case Characters.NewlineInString:
                        if ((options & ValuesModule.CtBoxQuotation) != 0) Write(OUT, "\n");
                        else Write(OUT, "^");
                        break;
                    case '"': Write(OUT, "~"); break;
                    case '@':
                        if ((options & ValuesModule.CtForArray) != 0) Write(OUT, "@{40}");
                        else { Write(OUT, "@@64"); escDigit = true; continue; }
                        break;
                    case '^':
                        if ((options & ValuesModule.CtBoxQuotation) != 0) Write(OUT, "^");
                        else if ((options & ValuesModule.CtForArray) != 0) Write(OUT, "@{5E}");
                        else { Write(OUT, "@@94"); escDigit = true; continue; }
                        break;
                    case '~':
                        if ((options & ValuesModule.CtForArray) != 0) Write(OUT, "@{7E}");
                        else { Write(OUT, "@@126"); escDigit = true; continue; }
                        break;
                    case '\\': Write(OUT, "@{5C}"); break;
                    case '\'':
                        if ((options & ValuesModule.CtExpandApostrophes) != 0)
                        {
                            // Apply Inform 7's convention on single quotation marks
                            if (i == from && p[i + 1] == 's' && (to == 3 || p[i + 2] == ' '))
                                Write(OUT, "'"); // allow apostrophe if appending e.g. "'s nose" to "Jane"
                            else if (i > 0 && p[i + 1] != 0 &&
                                Characters.IsAlphabetic(p[i - 1]) &&
                                Characters.IsAlphabetic(p[i + 1]))
                                Write(OUT, "'"); // allow apostrophe sandwiched between two letters
                            else
                                Write(OUT, "~"); // and otherwise convert to double-quote
                        }
                        else Write(OUT, "'");
                        break;
                    case '[':
                        if ((options & ValuesModule.CtRecogniseApostropheSubstitution) != 0 &&
                            p[i + 1] == '\'' && p[i + 2] == ']') { i += 2; Write(OUT, "'"); }
                        else if ((options & ValuesModule.CtRecogniseUnicodeSubstitution) != 0)
                        {
                            var n = ExpandUnisub(cm, OUT, p, i);
                            if (n == -1) Write(OUT, "["); else i = n;
                        }
                        else Write(OUT, "[");
                        break;
                    default:
                        if (i == from && (options & ValuesModule.CtCapitalise) != 0)
                            Put(OUT, Characters.ToUpper(p[i]));
                        else if (escDigit && Characters.IsDigit(p[i]))
                            cm.Foundation.WriteTo(OUT, "@{%02x}", (int)p[i]);
                        else
                            Put(OUT, p[i]);
                        break;
                }
                escDigit = false;
            }
        }
    }

    public static void FromWideStringForEmission(CompilerModule cm, TextStream? OUT, WideText p)
    {
        int i, from = 0, to = Wide.Len(p.AsSpan());
        if (p[0] == '"' && p[to - 1] == '"')
        {
            from++; to--;
        }
        for (i = from; i < to; i++)
        {
            switch (p[i])
            {
                case '\n': Write(OUT, " "); break;
                case '\t': Write(OUT, " "); break;
                case Characters.NewlineInString: Write(OUT, "\n"); break;
                case '\'':
                    // Rawly apply Inform 7's convention on single quotation marks
                    if (i == from && p[i + 1] == 's' && (to == 3 || p[i + 2] == ' '))
                        Write(OUT, "'");
                    else if (i > 0 && p[i + 1] != 0 &&
                        Characters.IsAlphabetic(p[i - 1]) &&
                        Characters.IsAlphabetic(p[i + 1]))
                        Write(OUT, "'");
                    else
                        Write(OUT, "\"");
                    break;
                default:
                    Put(OUT, p[i]);
                    break;
            }
        }
    }

    public static void BqFromWideString(CompilerModule cm, TextStream? OUT, WideText p)
    {
        int i, from = 0, to = Wide.Len(p.AsSpan());
        var escDigit = false;
        if (p[0] == '"' && p[to - 1] == '"')
        {
            from++; to--;
        }
        for (i = from; i < to; i++)
        {
            switch (p[i])
            {
                case '[':
                    {
                        var n = ExpandUnisub(cm, OUT, p, i);
                        if (n == -1) Write(OUT, "["); else i = n;
                        break;
                    }
                default:
                    // Upstream never sets esc_digit here, so this is always the plain case.
                    if (escDigit && Characters.IsDigit(p[i]))
                        cm.Foundation.WriteTo(OUT, "@{%02x}", (int)p[i]);
                    else
                        Put(OUT, p[i]);
                    break;
            }
            escDigit = false;
        }
    }

    public static void FromStream(CompilerModule cm, TextStream? OUT, TextStream? p, int options)
    {
        int i, from = 0, to = Str.Len(p);
        var escDigit = false;
        var i6 = (options & ValuesModule.CtI6) != 0;
        if ((options & ValuesModule.CtDequote) != 0 && Str.GetAt(p, from) == '"' && Str.GetAt(p, to - 1) == '"')
        {
            from++; to--;
        }
        if ((options & ValuesModule.CtRaw) != 0)
        {
            for (i = from; i < to; i++)
            {
                var c = Str.GetAt(p, i);
                if (i == from && (options & ValuesModule.CtCapitalise) != 0)
                    Put(OUT, Characters.ToUpper(c));
                else
                    Put(OUT, c);
            }
        }
        else
        {
            for (i = from; i < to; i++)
            {
                var c = Str.GetAt(p, i);
                switch (c)
                {
                    case '\n':
                        if ((options & ValuesModule.CtBoxQuotation) != 0) Write(OUT, "\"\n\"");
                        else Write(OUT, " ");
                        break;
                    case '\t':
                        if ((options & ValuesModule.CtBoxQuotation) != 0) Write(OUT, "\"\n\"");
                        else Write(OUT, " ");
                        break;
                    case Characters.NewlineInString:
                        if ((options & ValuesModule.CtBoxQuotation) != 0) Write(OUT, "\"\n\"");
                        else Write(OUT, "^");
                        break;
                    case '"':
                        if (i6) Write(OUT, "~");
                        else Put(OUT, c);
                        break;
                    case '@':
                        if (i6)
                        {
                            if ((options & ValuesModule.CtForArray) != 0) Write(OUT, "@{40}");
                            else { Write(OUT, "@@64"); escDigit = true; continue; }
                        }
                        else Put(OUT, c);
                        break;
                    case '^':
                        if (i6)
                        {
                            if ((options & ValuesModule.CtBoxQuotation) != 0) Write(OUT, "\"\n\"");
                            else if ((options & ValuesModule.CtForArray) != 0) Write(OUT, "@{5E}");
                            else { Write(OUT, "@@94"); escDigit = true; continue; }
                        }
                        else Put(OUT, c);
                        break;
                    case '~':
                        if (i6)
                        {
                            if ((options & ValuesModule.CtForArray) != 0) Write(OUT, "@{7E}");
                            else { Write(OUT, "@@126"); escDigit = true; continue; }
                        }
                        else Put(OUT, c);
                        break;
                    case '\\':
                        if (i6) Write(OUT, "@{5C}");
                        else Put(OUT, c);
                        break;
                    case '\'':
                        if ((options & ValuesModule.CtExpandApostrophes) != 0)
                        {
                            // Apply Inform 7's convention on single quotation marks, stream version
                            if (i == from && Str.GetAt(p, i + 1) == 's' &&
                                (to == 3 || Str.GetAt(p, i + 2) == ' '))
                                Write(OUT, "'");
                            else if (i > 0 && Str.GetAt(p, i + 1) != 0 &&
                                Characters.IsAlphabetic(Str.GetAt(p, i - 1)) &&
                                Characters.IsAlphabetic(Str.GetAt(p, i + 1)))
                                Write(OUT, "'");
                            else
                            {
                                if (i6) Write(OUT, "~");
                                else Write(OUT, "\"");
                            }
                        }
                        else Write(OUT, "'");
                        break;
                    case '[':
                        if ((options & ValuesModule.CtRecogniseApostropheSubstitution) != 0 &&
                            Str.GetAt(p, i + 1) == '\'' && Str.GetAt(p, i + 2) == ']')
                        {
                            i += 2; Write(OUT, "'");
                        }
                        else if ((options & ValuesModule.CtRecogniseUnicodeSubstitution) != 0)
                        {
                            var n = ExpandUnisubS(cm, OUT, p, i);
                            if (n == -1) Write(OUT, "["); else i = n;
                        }
                        else Write(OUT, "[");
                        break;
                    default:
                        if (i == from && (options & ValuesModule.CtCapitalise) != 0)
                            Put(OUT, Characters.ToUpper(c));
                        else if (escDigit && Characters.IsDigit(c))
                            cm.Foundation.WriteTo(OUT, "@{%02x}", (int)c);
                        else
                            Put(OUT, c);
                        break;
                }
                escDigit = false;
            }
        }
    }

    public static int ExpandUnisub(CompilerModule cm, TextStream? OUT, WideText p, int i)
    {
        if (p[i + 1] == 'u' && p[i + 2] == 'n' && p[i + 3] == 'i' && p[i + 4] == 'c'
            && p[i + 5] == 'o' && p[i + 6] == 'd' && p[i + 7] == 'e' && p[i + 8] == ' ')
        {
            var substitutionBuffer = Str.New();
            var j = i + 9;
            while (p[j] == ' ') j++;
            while (p[j] != 0 && p[j] != ']')
                Streams.PutC(p[j++], substitutionBuffer);
            if (p[j] == ']') return Substitute(cm, OUT, substitutionBuffer, j);
            else return -1;
        }
        else return -1;
    }

    public static int ExpandUnisubS(CompilerModule cm, TextStream? OUT, TextStream? p, int i)
    {
        if (Str.IncludesWideStringAt(p, "unicode ", i + 1))
        {
            var substitutionBuffer = Str.New();
            var j = i + 9;
            while (Str.GetAt(p, j) == ' ') j++;
            while (Str.GetAt(p, j) != 0 && Str.GetAt(p, j) != ']')
                Streams.PutC(Str.GetAt(p, j++), substitutionBuffer);
            if (Str.GetAt(p, j) == ']') return Substitute(cm, OUT, substitutionBuffer, j);
            else return -1;
        }
        else return -1;
    }

    // The common end of the two functions above: parse the character and write it.
    private static int Substitute(CompilerModule cm, TextStream? OUT, TextStream substitutionBuffer, int j)
    {
        var XW = cm.Words.Feeds.FeedText(substitutionBuffer);
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SUnicodeCharacter, XW) == 0) return -1;
        Put(OUT, unchecked((uint)Rvalues.ToUnicodePoint(cm, (ParseNode?)cm.Words.Nonterminals.MostRecentResultP)));
        return j;
    }

    public static void FromTextWithOptions(CompilerModule cm, TextStream? OUT, Wording W, int opts, int raw)
    {
        var lexer = cm.Words.Lexer;
        for (var j = Wordings.FirstWn(W); j >= 0 && j <= Wordings.LastWn(W); j++)
        {
            var p = raw != 0 ? lexer.WordRawText(j) : lexer.WordText(j);
            FromWideString(cm, OUT, p, opts);
            if (j < Wordings.LastWn(W)) Write(OUT, " ");
        }
    }

    public static void Comment(CompilerModule cm, TextStream? OUT, Wording W) => FromTextWithOptions(cm, OUT, W, 0, 0);

    public static void FromText(CompilerModule cm, TextStream? OUT, Wording W) => FromTextWithOptions(cm, OUT, W, 0, 1);
}
