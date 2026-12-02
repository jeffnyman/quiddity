// Ported from Inform 7, html module: Chapter 2/Paste Buttons.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Html;

/// <summary>
/// Buttons which, in the Inform user interface, paste text into the source when
/// clicked, and links which open files (upstream's <c>PasteButtons::</c>).
/// </summary>
public sealed class PasteButtons(HtmlModule h)
{
    /// <summary>
    /// Writes a character of the text to be pasted, escaping those which would be awkward
    /// inside a JavaScript string inside an HTML attribute.
    /// </summary>
    public void PutCodeChar(TextStream? output, uint c)
    {
        var f = h.Foundation;
        switch (c)
        {
            case '\t': f.WriteTo(output, "[=0x0009=]"); return;
            case '\n': case Characters.NewlineInString: f.WriteTo(output, "[=0x000A=]"); return;
            case '"': f.WriteTo(output, "[=0x0022=]"); return;
            case '&': f.WriteTo(output, "[=0x0026=]"); return;
            case '\'': f.WriteTo(output, "[=0x0027=]"); return;
            case '<': f.WriteTo(output, "[=0x003C=]"); return;
            case '>': f.WriteTo(output, "[=0x003E=]"); return;
            case '\\': f.WriteTo(output, "[=0x005C=]"); return;
            default: Streams.PutC(c, output); return;
        }
    }

    /// <summary>A paste button for the source text of a wording.</summary>
    public void PasteW(TextStream? output, Wording w) =>
        PasteInner(output, Wordings.FirstWn(w), Wordings.LastWn(w), null, null);

    public void PasteText(TextStream? output, TextStream? altStream) =>
        PasteInner(output, -1, -1, altStream, null);

    public void PasteTextUsing(TextStream? output, TextStream? altStream, TextStream? pasteIcon) =>
        PasteInner(output, -1, -1, altStream, pasteIcon);

    public void PasteInner(TextStream? output, int from, int to, TextStream? altStream, TextStream? pasteIcon)
    {
        var html = h.Foundation.Html;
        var link = Str.New();
        h.Foundation.WriteTo(link, "class=\"actionlink\" href=\"javascript:pasteCode(");
        Argument(link, from, to, altStream);
        h.Foundation.WriteTo(link, ")\"");
        html.OpenWith(output, "a", "%S", link);
        if (Str.Len(pasteIcon) == 0)
            html.TagWith(output, "img", "border=0 src=inform:/doc_images/paste.png");
        else
            h.Foundation.WriteTo(output, "%S", pasteIcon);
        html.Close(output, "a");
    }

    /// <summary>The newer style of paste button, a word rather than an icon.</summary>
    public void PasteTextNewStyle(TextStream? output, TextStream? matter)
    {
        var paste = Str.New();
        PasteIdeograph(paste);
        PasteTextUsing(output, matter, paste);
        h.Foundation.WriteTo(output, "&nbsp;");
    }

    public void PasteIdeograph(TextStream? output) =>
        h.Foundation.WriteTo(output, "<span class=\"actionbutton\">paste</span>");

    /// <summary>
    /// The argument of the JavaScript <c>pasteCode</c> function: the text of
    /// <paramref name="altStream"/>, if given, then that of words <paramref name="from"/>
    /// to <paramref name="to"/>, if <paramref name="from"/> is not negative.
    /// </summary>
    public void Argument(TextStream? output, int from, int to, TextStream? altStream)
    {
        h.Foundation.WriteTo(output, "'");
        if (altStream is not null)
            for (var i = 0; i < Str.Len(altStream); i++)
                PutCodeChar(output, Str.GetAt(altStream, i));
        if (from >= 0) ArgumentFromWords(output, from, to);
        h.Foundation.WriteTo(output, "'");
    }

    /// <summary>
    /// Reconstructs the source text of a run of words, approximately: the lexer has
    /// discarded the exact spacing, but kept enough to restore paragraphs, indentation
    /// and tabs.
    /// </summary>
    private void ArgumentFromWords(TextStream? output, int from, int to)
    {
        var lexer = h.Words.Lexer;
        var vocabulary = h.Words.Vocabulary;
        bool suppressSpace = false, followsParagraphBreak = false;
        var closeI6Position = -1;
        for (var i = from; i <= to; i++)
        {
            var p = lexer.WordRawText(i);
            if (lexer.Word(i) == vocabulary.ParBreakV)
            {
                PutCodeChar(output, '\n');
                PutCodeChar(output, '\n');
                suppressSpace = true;
                followsParagraphBreak = true;
                while (lexer.Word(i) == vocabulary.ParBreakV) i++;
                i--;
                continue;
            }
            var indentation = lexer.IndentationLevel(i);
            if (indentation > 0)
            {
                PutCodeChar(output, '\n');
                for (var j = 0; j < indentation - 1; j++) PutCodeChar(output, '\t');
                suppressSpace = true;
            }
            if (lexer.BreakBefore(i) == '\t' && !followsParagraphBreak)
            {
                PutCodeChar(output, '\t');
                suppressSpace = true;
            }
            followsParagraphBreak = false;
            if (!suppressSpace)
            {
                // Restore the space before this word, if there probably was one.
                if (i > from
                    && (p[1] != 0 || !lexer.IsPunctuation(p[0]) || p[0] == '(' || p[0] == '{' || p[0] == '}')
                    && !lexer.CompareWord(i - 1, vocabulary.OpenBracketV))
                    PutCodeChar(output, ' ');
            }
            suppressSpace = false;
            for (var j = 0; p[j] != 0; j++) PutCodeChar(output, p[j]);

            // Restore the "-)" which ends an Inform 6 inclusion.
            if (lexer.Word(i) == vocabulary.OpenI6V) closeI6Position = i + 1;
            if (closeI6Position == i)
            {
                PutCodeChar(output, '-');
                PutCodeChar(output, ')');
                PutCodeChar(output, ' ');
            }
        }
        PutCodeChar(output, '\n');
        PutCodeChar(output, '\n');
    }

    /// <summary>
    /// A link which asks the Inform user interface to open a file (or, if
    /// <paramref name="leaf"/> is null, a folder), shown as an image with the given
    /// attributes. Paths are written with <c>/</c> on every platform, so upstream's
    /// conversion of <c>\</c> on Windows is not needed.
    /// </summary>
    public void OpenFile(TextStream? output, Pathname? p, TextStream? leaf, string contents)
    {
        var f = h.Foundation;
        var fn = Str.New();
        if (leaf is not null) f.WriteTo(fn, "%f", Filenames.In(p, leaf));
        else f.WriteTo(fn, "%p", p);
        f.Html.OpenWith(output, "a", "href='javascript:project().openFile(\"%S\")'", fn);
        f.Html.TagWith(output, "img", "%s", contents);
        f.Html.Close(output, "a");
    }
}
