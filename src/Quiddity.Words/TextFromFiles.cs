// Ported from Inform 7, words module: Chapter 3/Text From Files.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Words;

/// <summary>A file of source text which has been read into the lexer (upstream's <c>source_file</c>).</summary>
public sealed class SourceFile : Allocated
{
    public Filename? Name { get; set; }

    /// <summary>The word count, omitting comments and verbatim matter.</summary>
    public int WordsOfSource { get; set; }

    /// <summary>The words read from the file.</summary>
    public Wording TextRead { get; set; }

    /// <summary>The word count for text in double quotes.</summary>
    public int WordsOfQuotedText { get; set; }

    /// <summary>For the client to attach some meaning.</summary>
    public object? YourRef { get; set; }

    /// <summary>The text of the file, up to any torn-off documentation.</summary>
    public TextStream BodyText { get; set; } = null!;

    /// <summary>Documentation after a <c>---- documentation ----</c> line, if any.</summary>
    public TextStream TornOffDocumentation { get; set; } = null!;

    /// <summary>For a literate web, its tangled text, which is read instead of the file.</summary>
    public TextStream Tangled { get; set; } = null!;

    /// <summary>The read position in <see cref="Tangled"/>, or -1 if reading the file.</summary>
    public int TangledPosition { get; set; }

    internal Utf8CharacterReader? reader;
}

/// <summary>Reading source files into the lexer (upstream's <c>TextFromFiles::</c>).</summary>
public sealed class TextFromFiles(WordsModule w)
{
    /// <summary>
    /// Set by the literate module to tangle a web into the text of a source file, as
    /// upstream does when <c>LITERATE_MODULE</c> is present: given the web, it writes
    /// the text to be lexed. If unset, a web is ignored and the file is read.
    /// </summary>
    public Action<TextStream, object>? TangleWeb { get; set; }

    public SourceFile NewSf(Filename? f, byte[]? contents, object? web, object? reference, UnicodeHandling mode)
    {
        var sf = w.Foundation.Memory.Create<SourceFile>();
        sf.WordsOfSource = 0;
        sf.WordsOfQuotedText = 0;
        sf.reader = contents is null ? null : new Utf8CharacterReader(contents, mode);
        sf.YourRef = reference;
        sf.Name = f;
        sf.BodyText = Str.New();
        sf.TornOffDocumentation = Str.New();
        sf.Tangled = Str.New();
        sf.TangledPosition = -1;
        if (web is not null && TangleWeb is not null)
        {
            TangleWeb(sf.Tangled, web);
            sf.TangledPosition = 0;
        }
        return sf;
    }

    public static uint NextChar(SourceFile sf)
    {
        if (sf.TangledPosition < 0)
            return sf.reader?.Next() ?? TextFiles.EndOfFile;
        var c = Str.GetAt(sf.Tangled, sf.TangledPosition++);
        if (c == 0) return TextFiles.EndOfFile;
        return c;
    }

    /// <summary>
    /// Reads the contents of a file into the lexer, returning the source file made.
    /// <paramref name="leaf"/> describes the file in problem messages.
    /// </summary>
    public SourceFile FeedOpenFileIntoLexer(Filename? f, byte[]? contents, object? web, TextStream? leaf,
        bool documentationOnly, object? reference, UnicodeHandling mode, bool expanding)
    {
        var lexer = w.Lexer;
        var sf = NewSf(f, contents, web, reference, mode);
        uint cr, lastCr, nextCr, readCr, newlineChar = 0;
        var tornOff = false;

        lexer.FeedBegins(new SourceLocation(sf, 1));
        lexer.LexerDivideStringsAtTextSubstitutions = expanding;
        if (documentationOnly) lexer.LexerWaitForDashes = true;

        cr = ' ';
        nextCr = NextChar(sf);
        if (nextCr == 0xFEFF) nextCr = NextChar(sf);
        if (nextCr != TextFiles.EndOfFile)
        {
            while (true)
            {
                readCr = NextChar(sf);
                if (nextCr == TextFiles.EndOfFile) break;
                lastCr = cr;
                cr = nextCr;
                nextCr = readCr;
                switch (cr)
                {
                    case 0x0A:
                        if (newlineChar == 0x0D)
                        {
                            newlineChar = 0;
                            continue;
                        }
                        newlineChar = cr;
                        cr = '\n';
                        break;
                    case 0x0D:
                        if (newlineChar == 0x0A)
                        {
                            newlineChar = 0;
                            continue;
                        }
                        newlineChar = cr;
                        cr = '\n';
                        break;
                    default:
                        newlineChar = 0;
                        break;
                }
                if (tornOff)
                {
                    Streams.PutC(cr, sf.TornOffDocumentation);
                }
                else
                {
                    Streams.PutC(cr, sf.BodyText);
                    lexer.FeedTriplet(lastCr, cr, nextCr);
                    tornOff = lexer.DetectTearOff();
                }
            }
        }

        sf.TextRead = lexer.FeedEnds(true, leaf);

        foreach (var wc in sf.TextRead.WordNumbers())
            sf.WordsOfSource += WordCount(wc);
        if (tornOff) TidyTornOff(sf);
        return sf;
    }

    private static void TidyTornOff(SourceFile sf)
    {
        Str.TrimWhiteSpace(sf.TornOffDocumentation);
        if (Str.GetFirstChar(sf.TornOffDocumentation) == '\n')
            Str.DeleteFirstCharacter(sf.TornOffDocumentation);
        Streams.PutC('\n', sf.TornOffDocumentation);
        Str.TrimWhiteSpace(sf.BodyText);
        int quads = 0, i = Str.Len(sf.BodyText) - 1;
        for (; i >= 0; i--)
        {
            if (IsQuad(sf.BodyText, i))
            {
                i--;
                quads++;
                break;
            }
        }
        for (; i >= 0; i--)
        {
            if (IsQuad(sf.BodyText, i))
            {
                i--;
                quads++;
                break;
            }
        }
        if (quads == 2) Str.Truncate(sf.BodyText, i);
    }

    private static bool IsQuad(TextStream s, int i) =>
        Str.GetAt(s, i) == '-' && Str.GetAt(s, i + 1) == '-' && Str.GetAt(s, i + 2) == '-' && Str.GetAt(s, i + 3) == '-';

    /// <summary>Reads a file into the lexer, or returns null if it cannot be opened.</summary>
    public SourceFile? FeedIntoLexer(Filename f, object? reference) => FeedFile(f, reference, false);

    /// <summary>As <see cref="FeedIntoLexer"/>, but dividing quoted text at substitutions.</summary>
    public SourceFile? FeedIntoLexerExpanding(Filename f, object? reference) => FeedFile(f, reference, true);

    private SourceFile? FeedFile(Filename f, object? reference, bool expanding)
    {
        byte[] contents;
        using (var handle = Filenames.OpenForReading(w.Foundation, f))
        {
            if (handle is null) return null;
            using var buffer = new MemoryStream();
            handle.CopyTo(buffer);
            contents = buffer.ToArray();
        }
        return FeedOpenFileIntoLexer(f, contents, null, Filenames.GetLeafname(f), false, reference,
            UnicodeHandling.Unicode, expanding);
    }

    /// <summary>The number of words a lexer word counts as, for the word count of the source.</summary>
    public int WordCount(int wc)
    {
        var n = 0;
        var p = w.Lexer.WordText(wc);
        if (p[0] == '"')
        {
            // Count the words in a quoted text
            p += 1;
            while (p[0] != 0)
            {
                while (p[0] == ' ' || p[0] == Characters.NewlineInString) p += 1;
                if (p[0] == '"' || p[0] == 0) break;
                n++;
                while (p[0] != ' ' && p[0] != Characters.NewlineInString && p[0] != '"' && p[0] != 0) p += 1;
            }
        }
        else
        {
            // A word counts unless it is punctuation, a stroke or a paragraph break
            if (w.Lexer.Word(wc) != w.Vocabulary.ParBreakV)
                for (; p[0] != 0; p += 1)
                    if (!w.Lexer.IsPunctuation(p[0]) && p[0] != '|')
                    {
                        n++;
                        break;
                    }
        }
        return n;
    }

    public static int TotalWordCount(SourceFile? sf) => sf is null ? 0 : sf.WordsOfSource + sf.WordsOfQuotedText;

    public static int LastLexedWord(SourceFile sf) => Wordings.LastWn(sf.TextRead);

    public static TextStream TornOffDocumentation(SourceFile sf) => sf.TornOffDocumentation;

    public static Filename? GetFilename(SourceFile? sf)
    {
        if (sf is null) InternalErrorException.Raise("tried to read filename of null source file", "services/words-module/Chapter 3/Text From Files.w", 243);
        return sf!.Name;
    }

    /// <summary>The source file whose filename ends with (or is a suffix of) the given text, if any.</summary>
    public SourceFile? FilenameToSourceFile(TextStream? name2)
    {
        var l2 = Str.Len(name2);
        foreach (var sf in w.Foundation.Memory.LoopOver<SourceFile>())
        {
            var name1 = Str.New();
            w.Foundation.WriteTo(name1, "%f", sf.Name);
            var l1 = Str.Len(name1);
            var minl = l1 < l2 ? l1 : l2;
            if (Str.SuffixEq(name1, name2, minl)) return sf;
        }
        return null;
    }
}
