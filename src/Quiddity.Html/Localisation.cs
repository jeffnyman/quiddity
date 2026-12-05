// Ported from Inform 7, html module: Chapter 2/Localisation.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Html;

/// <summary>
/// Fixed wordings of text keyed by path-like identifiers such as
/// <c>Index.Pages.Kinds.Caption</c>, so that they can be produced in several languages
/// (upstream's <c>localisation_dictionary</c>).
/// </summary>
public sealed class LocalisationDictionary
{
    public Dict Texts { get; } = Dictionaries.New(256, true);
}

/// <summary>
/// Reading localisation dictionaries from files, and writing their texts with values
/// substituted in (upstream's <c>Localisation::</c>).
/// </summary>
public sealed class Localisation(HtmlModule h)
{
    public static LocalisationDictionary New() => new();

    public static TextStream? Read(LocalisationDictionary d, TextStream? key) => Dictionaries.GetText(d.Texts, key);

    public void Define(LocalisationDictionary d, TextStream? key, TextStream? value)
    {
        var to = Dictionaries.CreateText(d.Texts, key);
        Str.Clear(to);
        h.Foundation.WriteTo(to, "%S", value);
    }

    /// <summary>
    /// Stocks a dictionary from a UTF-8 file, in which <c>#</c> begins a comment line and
    /// <c>%KEY = ...</c> defines a key, whose text runs on until the next key. Later
    /// definitions of a key replace earlier ones. Returns false if the file cannot be opened.
    /// </summary>
    public bool StockFromFile(Filename localisationFile, LocalisationDictionary d)
    {
        var f = h.Foundation;
        byte[] contents;
        using (var handle = Filenames.OpenForReading(h.Foundation, localisationFile))
        {
            if (handle is null)
            {
                f.Log("Failed to load localisation file at: %f\n", localisationFile);
                return false;
            }
            using var buffer = new MemoryStream();
            handle.CopyTo(buffer);
            contents = buffer.ToArray();
        }

        int col = 1, line = 1;
        var nwsol = false; // a non-whitespace character has been seen on this line
        var reader = new Utf8CharacterReader(contents, UnicodeHandling.None);
        uint cr;
        var key = Str.New();
        var value = Str.New();

        void ReadCharacter()
        {
            cr = reader.Next();
            col++;
            if (cr is 10 or 13)
            {
                col = 0;
                nwsol = false;
                line++;
            }
        }

        void DefineKey()
        {
            Str.TrimWhiteSpace(value);
            Str.TrimAllWhiteSpaceAtEnd(value);
            if (Str.Len(value) == 0)
            {
                var err = Str.New();
                f.WriteTo(err, "key '%%%S' has no text", key);
                Error(localisationFile, line, col, err);
            }
            else
            {
                Define(d, key, value);
            }
        }

        do
        {
            ReadCharacter();
            if (cr == TextFiles.EndOfFile) break;
            if (cr == '#' && !nwsol)
            {
                // Skip the rest of a comment line. At the end of the file, upstream goes on
                // reading until the column count overflows round to 0; the result is the same.
                while (col != 0)
                {
                    ReadCharacter();
                    if (cr == TextFiles.EndOfFile) col = 0;
                }
            }
            else if (cr == '%' && !nwsol)
            {
                // Begin a new key, ending the previous one.
                if (Str.Len(key) > 0) DefineKey();
                Str.Clear(key);
                Str.Clear(value);
                while (true)
                {
                    ReadCharacter();
                    if (cr == '=' || cr == TextFiles.EndOfFile) break;
                    if (!Characters.IsWhitespace(cr)) Streams.PutC(cr, key);
                }
                if (cr == '=')
                {
                    while (true)
                    {
                        ReadCharacter();
                        if (Characters.IsWhitespace(cr)) continue;
                        break;
                    }
                }
            }
            else if (!Characters.IsWhitespace(cr)) nwsol = true;
            if (cr == TextFiles.EndOfFile) break;
            if (Str.Len(key) > 0)
            {
                if (!Characters.IsWhitespace(cr) || Str.Len(value) > 0) Streams.PutC(cr, value);
            }
            else if (!Characters.IsWhitespace(cr))
            {
                Error(localisationFile, line, col, Str.Literal("extraneous matter appears before first %key"));
            }
        } while (cr != TextFiles.EndOfFile);
        if (Str.Len(key) > 0) DefineKey();
        return true;
    }

    public void Error(Filename? file, int line, int col, TextStream? err) =>
        h.Foundation.Log("Localisation file error: %f, line %d:%d: %S\n", file, line, col, err);

    // ------------------------------------------------------------------------
    // Writers

    public void Bold(TextStream? output, LocalisationDictionary d, TextStream? key)
    {
        h.Foundation.WriteTo(output, "<b>");
        Roman(output, d, key);
        h.Foundation.WriteTo(output, "</b>");
    }

    public void Italic(TextStream? output, LocalisationDictionary d, TextStream? key)
    {
        h.Foundation.WriteTo(output, "<i>");
        Roman(output, d, key);
        h.Foundation.WriteTo(output, "</i>");
    }

    public void Roman(TextStream? output, LocalisationDictionary d, TextStream? key) =>
        WriteGeneral(output, d, key, new TextStream?[10]);

    public void BoldT(TextStream? output, LocalisationDictionary d, TextStream? key, TextStream? val1)
    {
        h.Foundation.WriteTo(output, "<b>");
        RomanT(output, d, key, val1);
        h.Foundation.WriteTo(output, "</b>");
    }

    public void ItalicT(TextStream? output, LocalisationDictionary d, TextStream? key, TextStream? val1)
    {
        h.Foundation.WriteTo(output, "<i>");
        RomanT(output, d, key, val1);
        h.Foundation.WriteTo(output, "</i>");
    }

    public void RomanT(TextStream? output, LocalisationDictionary d, TextStream? key, TextStream? val1)
    {
        var vals = new TextStream?[10];
        vals[1] = val1;
        WriteGeneral(output, d, key, vals);
    }

    public void RomanI(TextStream? output, LocalisationDictionary d, TextStream? key, int val1)
    {
        var vals = new TextStream?[10];
        vals[1] = Number(val1);
        WriteGeneral(output, d, key, vals);
    }

    public void BoldTT(TextStream? output, LocalisationDictionary d, TextStream? key, TextStream? val1, TextStream? val2)
    {
        h.Foundation.WriteTo(output, "<b>");
        RomanTT(output, d, key, val1, val2);
        h.Foundation.WriteTo(output, "</b>");
    }

    public void ItalicTT(TextStream? output, LocalisationDictionary d, TextStream? key, TextStream? val1, TextStream? val2)
    {
        h.Foundation.WriteTo(output, "<i>");
        RomanTT(output, d, key, val1, val2);
        h.Foundation.WriteTo(output, "</i>");
    }

    public void RomanTT(TextStream? output, LocalisationDictionary d, TextStream? key, TextStream? val1, TextStream? val2)
    {
        var vals = new TextStream?[10];
        vals[1] = val1;
        vals[2] = val2;
        WriteGeneral(output, d, key, vals);
    }

    public void RomanII(TextStream? output, LocalisationDictionary d, TextStream? key, int val1, int val2)
    {
        var vals = new TextStream?[10];
        vals[1] = Number(val1);
        vals[2] = Number(val2);
        WriteGeneral(output, d, key, vals);
    }

    public void RomanTI(TextStream? output, LocalisationDictionary d, TextStream? key, TextStream? val1, int val2)
    {
        var vals = new TextStream?[10];
        vals[1] = val1;
        vals[2] = Number(val2);
        WriteGeneral(output, d, key, vals);
    }

    public void RomanIT(TextStream? output, LocalisationDictionary d, TextStream? key, int val1, TextStream? val2)
    {
        var vals = new TextStream?[10];
        vals[1] = Number(val1);
        vals[2] = val2;
        WriteGeneral(output, d, key, vals);
    }

    public void WriteTTT(TextStream? output, LocalisationDictionary d, TextStream? key,
        TextStream? val1, TextStream? val2, TextStream? val3)
    {
        var vals = new TextStream?[10];
        vals[1] = val1;
        vals[2] = val2;
        vals[3] = val3;
        WriteGeneral(output, d, key, vals);
    }

    public void WriteITI(TextStream? output, LocalisationDictionary d, TextStream? key, int val1, TextStream? val2, int val3)
    {
        var vals = new TextStream?[10];
        vals[1] = Number(val1);
        vals[2] = val2;
        vals[3] = Number(val3);
        WriteGeneral(output, d, key, vals);
    }

    private TextStream Number(int n)
    {
        var s = Str.New();
        h.Foundation.WriteTo(s, "%d", n);
        return s;
    }

    /// <summary>
    /// Writes the text for a key: <c>*1</c> to <c>*9</c> become the values given (and
    /// <c>*</c> followed by anything else becomes that character), <c>|</c> becomes a line
    /// break followed by italics, and <c>&lt;REF&gt;</c> becomes a link to the documentation
    /// if <c>REF</c> begins with an upper-case letter.
    /// </summary>
    public void WriteGeneral(TextStream? output, LocalisationDictionary d, TextStream? key, TextStream?[] vals)
    {
        var f = h.Foundation;
        var prototype = Read(d, key);
        var italicsOpen = false;
        for (var i = 0; i < Str.Len(prototype); i++)
        {
            var c = Str.GetAt(prototype, i);
            switch (c)
            {
                case '*':
                    {
                        var nc = Str.GetAt(prototype, i + 1);
                        var n = (int)nc - '0';
                        if (n is >= 0 and <= 9) f.WriteTo(output, "%S", vals[n]);
                        else Streams.PutC(nc, output);
                        i++;
                        break;
                    }
                case '|':
                    if (italicsOpen) f.WriteTo(output, "</i>");
                    f.Html.Tag(output, "br");
                    f.WriteTo(output, "<i>");
                    italicsOpen = true;
                    break;
                case '<':
                    {
                        var link = Str.New();
                        i++;
                        while (i < Str.Len(prototype) && Str.GetAt(prototype, i) != '>')
                            Streams.PutC(Str.GetAt(prototype, i++), link);
                        if (Characters.IsUpper(Str.GetAt(link, 0)))
                        {
                            f.WriteTo(output, "&nbsp;");
                            h.DocReferences.Link(output, link);
                        }
                        else
                        {
                            f.WriteTo(output, "<%S>", link);
                        }
                        break;
                    }
                default:
                    Streams.PutC(c, output);
                    break;
            }
        }
        if (italicsOpen) f.WriteTo(output, "</i>");
    }
}
