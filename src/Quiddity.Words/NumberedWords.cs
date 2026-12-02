// Ported from Inform 7, words module: Chapter 2/Numbered Words.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Words;

/// <summary>Tests and changes to individual words, by word number (upstream's <c>Word::</c>).</summary>
public sealed class Word(WordsModule w)
{
    public const uint TextSubstitutionBegin = '[';
    public const uint TextSubstitutionEnd = ']';

    public bool CompareByStrcmp(int wn, string t) => Wide.Cmp(w.Lexer.WordText(wn).AsSpan(), Wide.CodePoints(t)) == 0;

    public bool CompareRawByStrcmp(int wn, string t) => Wide.Cmp(w.Lexer.WordRawText(wn).AsSpan(), Wide.CodePoints(t)) == 0;

    /// <summary>
    /// Whether the square brackets in a text are properly paired and not nested:
    /// <c>true</c> or <c>false</c>, or null (upstream's <c>NOT_APPLICABLE</c>) if it has none.
    /// </summary>
    public static bool? WellFormedTextRoutine(WideText fw)
    {
        bool? escaped = null;
        for (var i = 0; fw[i] != 0; i++)
        {
            if (fw[i] == TextSubstitutionBegin)
            {
                if (escaped == true) return false;
                escaped = true;
            }
            if (fw[i] == TextSubstitutionEnd)
            {
                if (escaped != true) return false;
                escaped = false;
            }
        }
        if (escaped is null) return null;
        return escaped != true;
    }

    /// <summary>Whether a text contains a square bracket at all.</summary>
    public static bool PerhapsIllFormedTextRoutine(WideText fw)
    {
        for (var i = 0; fw[i] != 0; i++)
        {
            if (fw[i] == TextSubstitutionBegin) return true;
            if (fw[i] == TextSubstitutionEnd) return true;
        }
        return false;
    }

    /// <summary>Whether a word is capitalized where the start of a sentence would not explain it.</summary>
    public bool UnexpectedlyUpperCase(int wn)
    {
        if (wn < 1) return false;
        var v = w.Vocabulary;
        if (w.Lexer.CompareWord(wn - 1, v.FullStopV)) return false;
        if (w.Lexer.CompareWord(wn - 1, v.ParBreakV)) return false;
        if (w.Lexer.CompareWord(wn - 1, v.ColonV)) return false;
        if (Characters.IsUpper(w.Lexer.WordRawText(wn)[0]))
        {
            if (TextEndingSentence(wn - 1)) return false;
            return true;
        }
        return false;
    }

    /// <summary>The number of single quotation marks at the ends of the word (0, 1 or 2).</summary>
    public int SinglyQuoted(int wn)
    {
        if (wn < 1) return 0;
        var p = w.Lexer.WordRawText(wn);
        var qc = 0;
        if (p[0] == '\'') qc++;
        if (p.Length > 1 && p[p.Length - 1] == '\'') qc++;
        return qc;
    }

    /// <summary>Whether a word is quoted text ending a sentence, such as <c>"Hello."</c>.</summary>
    public bool TextEndingSentence(int wn)
    {
        var p = w.Lexer.WordRawText(wn);
        if (p[0] != '"') return false;
        p += p.Length - 2;
        if (p[0] == '.' && p[1] == '"') return true;
        if (p[0] == '?' && p[1] == '"') return true;
        if (p[0] == '!' && p[1] == '"') return true;
        p -= 1;
        if (p[0] == '.' && p[1] == ')' && p[2] == '"') return true;
        if (p[0] == '?' && p[1] == ')' && p[2] == '"') return true;
        if (p[0] == '!' && p[1] == ')' && p[2] == '"') return true;
        if (p[0] == '.' && p[1] == '\'' && p[2] == '"') return true;
        if (p[0] == '?' && p[1] == '\'' && p[2] == '"') return true;
        if (p[0] == '!' && p[1] == '\'' && p[2] == '"') return true;
        return false;
    }

    /// <summary>Removes the quotation marks, and spaces just inside them, from a quoted-text word.</summary>
    public void Dequote(int wn)
    {
        var previousText = w.Lexer.WordText(wn);
        if (previousText[0] != '"') return;
        w.Lexer.SetWordRawText(wn, w.Lexer.CopyToMemory(w.Lexer.WordRawText(wn)));
        var dequotedText = previousText + 1;
        while (dequotedText[0] == ' ') dequotedText += 1;
        if (dequotedText.Length > 0 && dequotedText[dequotedText.Length - 1] == '"')
            dequotedText.Set(dequotedText.Length - 1, 0);
        while (dequotedText.Length > 0 && dequotedText[dequotedText.Length - 1] == ' ')
            dequotedText.Set(dequotedText.Length - 1, 0);
        w.Lexer.SetWordText(wn, dequotedText);
        w.Foundation.LogIf(WordsModule.VocabularyDA, "Dequoting word %d <%w> to <%w>\n",
            wn, previousText, dequotedText);
        w.Vocabulary.IdentifyWord(wn);
        w.Vocabulary.SetRawExemplarToText(wn);
    }

    /// <summary>Writes a word as an Inform 6 dictionary word, in single quotes.</summary>
    public static void CompileToI6Dictionary(FoundationModule f, TextStream? output, WideText p, bool pluralise)
    {
        var n = 0;
        f.WriteTo(output, "'");
        for (var c = 0; p[c] != 0; c++)
        {
            switch (p[c])
            {
                case '/':
                    if (p[1] == 0) f.WriteTo(output, "@{2F}");
                    else f.WriteTo(output, "/");
                    break;
                case '\'': f.WriteTo(output, "^"); break;
                case '^': f.WriteTo(output, "@{5E}"); break;
                case '~': f.WriteTo(output, "@{7E}"); break;
                case '@': f.WriteTo(output, "@{40}"); break;
                default: Streams.PutC(p[c], output); break;
            }
            if (n++ > 32) break;
        }
        if (pluralise) f.WriteTo(output, "//p");
        else if (p.Length == 1) f.WriteTo(output, "//");
        f.WriteTo(output, "'");
    }
}
