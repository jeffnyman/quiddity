// Ported from Inform 7, words module: Chapter 3/Feeds.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Words;

/// <summary>Feeding text other than whole files into the lexer (upstream's <c>Feeds::</c>).</summary>
public sealed class Feeds(WordsModule w)
{
    /// <summary>Starts a run of feeds which will be returned as one wording (upstream's <c>feed_t</c> is the first word number).</summary>
    public int Begin() => w.Lexer.LexerWordcount;

    /// <summary>The wording made by every feed since <see cref="Begin"/>.</summary>
    public Wording End(int id) => Wordings.New(id, w.Lexer.LexerWordcount - 1);

    public Wording FeedCString(string text) => FeedCStringFull(text, false, null, false);

    public Wording FeedText(TextStream? text) => FeedTextFull(text, false, null);

    public Wording FeedCStringExpandingStrings(string text) => FeedCStringFull(text, true, null, false);

    public Wording FeedTextExpandingStrings(TextStream? text) => FeedTextFull(text, true, null);

    public Wording FeedTextPunctuated(TextStream? text, string pmarks) => FeedTextFull(text, false, pmarks);

    private void StartFeed(bool expand, string? nonstandard)
    {
        var lexer = w.Lexer;
        lexer.FeedBegins(Lexer.AsIfFromNowhere());
        lexer.LexerDivideStringsAtTextSubstitutions = expand;
        lexer.LexerAllowI6Escapes = true;
        if (nonstandard is not null)
        {
            lexer.LexerPunctuationMarks = nonstandard;
            lexer.LexerAllowI6Escapes = false;
        }
        else
        {
            lexer.LexerPunctuationMarks = Lexer.StandardPunctuationMarks;
        }
    }

    private Wording EndFeed()
    {
        var lexw = w.Lexer.FeedEnds(false, null);
        w.Vocabulary.IdentifyWordRange(lexw);
        return lexw;
    }

    /// <summary>Feeds a string, as upstream feeds a wide C string.</summary>
    public Wording FeedCStringFull(string text, bool expand, string? nonstandard, bool breakAtSlashes)
    {
        StartFeed(expand, nonstandard);
        w.Lexer.LexerBreakAtSlashes = breakAtSlashes;
        var codes = Wide.CodePoints(text);
        uint At(int i) => i < codes.Length ? codes[i] : 0;
        for (var i = 0; At(i) != 0; i++)
        {
            var lastCr = i > 0 ? At(i - 1) : TextFiles.EndOfFile;
            var cr = At(i);
            var nextCr = cr != 0 ? At(i + 1) : TextFiles.EndOfFile;
            w.Lexer.FeedTriplet(lastCr, cr, nextCr);
        }
        return EndFeed();
    }

    /// <summary>Feeds a wide C string held in memory (as upstream's <c>Feeds::feed_C_string_full</c> on an <c>inchar32_t *</c>).</summary>
    public Wording FeedWideStringFull(WideText text, bool expand, string? nonstandard, bool breakAtSlashes)
    {
        StartFeed(expand, nonstandard);
        w.Lexer.LexerBreakAtSlashes = breakAtSlashes;
        for (var i = 0; text[i] != 0; i++)
        {
            var lastCr = i > 0 ? text[i - 1] : TextFiles.EndOfFile;
            var cr = text[i];
            var nextCr = cr != 0 ? text[i + 1] : TextFiles.EndOfFile;
            w.Lexer.FeedTriplet(lastCr, cr, nextCr);
        }
        return EndFeed();
    }

    public Wording FeedTextFull(TextStream? text, bool expand, string? nonstandard)
    {
        StartFeed(expand, nonstandard);
        for (int i = 0, l = Str.Len(text); i < l; i++)
        {
            var lastCr = i > 0 ? Str.GetAt(text, i - 1) : TextFiles.EndOfFile;
            var cr = Str.GetAt(text, i);
            var nextCr = cr != 0 ? Str.GetAt(text, i + 1) : TextFiles.EndOfFile;
            w.Lexer.FeedTriplet(lastCr, cr, nextCr);
        }
        return EndFeed();
    }

    /// <summary>Copies existing words to the end of the word array.</summary>
    public Wording FeedWording(Wording wd) => w.Lexer.SpliceWords(wd);
}
