// Ported from inweb, foundation module: Chapter 5/Inform-Flavoured Markdown.w (the code-block
// rendering compiled only when the literate module is present)
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>
/// Renders code blocks in Inform-flavoured Markdown with syntax colouring. Upstream's
/// foundation does this itself, but only when the literate module is present (it uses
/// the painter), so the port keeps the code here and installs it as foundation's
/// <see cref="InformFlavouredMarkdown.CodeBlockRenderer"/> hook.
/// </summary>
public sealed class InformCodeBlocks(LiterateModule lit)
{
    private FoundationModule F => lit.Foundation;

    private Html H => F.Html;

    private MdRenderer Renderer => F.Markdown.Renderer;

    /// <summary>Upstream's <c>unique_i7_code_anchor_count</c>.</summary>
    private int uniqueI7CodeAnchorCount;

    public void InstallMarkdownHook() => F.Markdown.InformFlavoured.CodeBlockRenderer = Render;

    /// <summary>Renders a code block in the given language: Inform source, problem messages, or other code.</summary>
    public void Render(TextStream? output, MarkdownItem md, TextStream language, int mode)
    {
        if (Str.EqInsensitive(language, Str.Literal("inform")) || Str.EqInsensitive(language, Str.Literal("inform7")))
            RenderInform(output, md, mode);
        else if (Str.EqInsensitive(language, Str.Literal("problems")))
            RenderProblems(output, md, mode);
        else
            RenderOther(output, md, language, mode);
    }

    private void RenderInform(TextStream? output, MarkdownItem md, int mode)
    {
        uniqueI7CodeAnchorCount++;
        var codeComment = Str.New();
        F.WriteTo(codeComment, "START CODE \"code%d\"", uniqueI7CodeAnchorCount);
        H.Comment(output, codeComment);
        H.OpenWith(output, "blockquote", "class=\"extract-inform7\"");
        H.OpenWith(output, "a", "id=\"code%d\"", uniqueI7CodeAnchorCount);
        H.Close(output, "a");
        if (md.UserState is MarkdownItem first && first == md)
        {
            var accumulated = Str.New();
            for (var ch = first; ch is not null; ch = ch.Next)
                if (ch.Type == Mit.CodeBlock && ch.UserState is MarkdownItem latest && first == latest)
                {
                    if (ch != first) F.WriteTo(accumulated, "\n");
                    F.WriteTo(accumulated, "%S", ch.Stashed);
                }
            F.Markdown.InformFlavoured.PasteTextNewStyle?.Invoke(output, accumulated);
        }
        var colouring = Str.New();
        var defaultLanguage = lit.Languages.FindWithoutContext(Str.Literal("Inform7"));
        var pl = defaultLanguage;
        if (pl is not null)
        {
            Painter.ResetSyntaxColouring(lit.PainterState, pl);
            Painter.SyntaxColour(lit.PainterState, pl, null, md.Stashed, colouring, false, true);
            if (Str.Eq(pl.LanguageName, Str.Literal("Inform")))
            {
                var ts = false;
                for (var i = 0; i < Str.Len(colouring); i++)
                {
                    if (Str.GetAt(colouring, i) == Painter.StringColour)
                    {
                        var c = Str.GetAt(md.Stashed, i);
                        if (c == '[') ts = true;
                        if (ts) Str.PutAt(colouring, i, Painter.ExtractColour);
                        if (c == ']') ts = false;
                    }
                    else
                    {
                        ts = false;
                    }
                }
            }
        }

        H.BeginSpan(output, Str.Literal("indexdullblue"));
        var state = new TableState();
        var line = Str.New();
        var lineColouring = Str.New();
        for (var k = 0; k < Str.Len(md.Stashed); k++)
        {
            if (Str.GetAt(md.Stashed, k) == '\n')
            {
                InformLine(output, pl, line, lineColouring, mode, state);
                Str.Clear(line);
                Str.Clear(lineColouring);
            }
            else
            {
                Streams.PutC(Str.GetAt(md.Stashed, k), line);
                Streams.PutC(Str.GetAt(colouring, k), lineColouring);
            }
            if (k == Str.Len(md.Stashed) - 1 && Str.Len(line) > 0)
                InformLine(output, pl, line, lineColouring, mode, state);
        }
        if (state.Tabulating) EndTable(output);
        H.Close(output, "span");
        H.Close(output, "blockquote");
        H.Comment(output, Str.Literal("END CODE"));
    }

    private sealed class TableState
    {
        public bool Tabulating;
        public bool Tabular;
        public int LineCount;
    }

    /// <summary>Renders one line of Inform source, setting out tables as HTML tables.</summary>
    private void InformLine(TextStream? output, ProgrammingLanguage? pl, TextStream line, TextStream lineColouring,
        int mode, TableState s)
    {
        s.LineCount++;
        if (Str.IsWhitespace(line)) s.Tabular = false;
        var mr = new MatchResults();
        if (Regexp.Match(mr, line, "Table %c*")) s.Tabular = true;
        if (s.Tabular)
        {
            if (s.Tabulating)
            {
                H.FirstHtmlColumn(output, 0);
                int cellFrom, cellTo, i = 0;
                cellFrom = i;
                cellTo = cellFrom;
                H.BeginSpan(output, Str.Literal("indexdullblue"));
                for (; i < Str.Len(line); i++)
                {
                    if (Str.GetAt(line, i) == '\t')
                    {
                        SyntaxColouredCode(output, pl, line, lineColouring, cellFrom, cellTo, mode);
                        H.EndSpan(output);
                        H.NextHtmlColumn(output, 0);
                        while (Str.GetAt(line, i) == '\t') i++;
                        cellFrom = i;
                        cellTo = cellFrom;
                        H.BeginSpan(output, Str.Literal("indexdullblue"));
                        i--;
                    }
                    else
                    {
                        cellTo++;
                    }
                }
                SyntaxColouredCode(output, pl, line, lineColouring, cellFrom, cellTo, mode);
                H.EndSpan(output);
                H.EndHtmlRow(output);
            }
            else
            {
                PlainLine(output, pl, line, lineColouring, mode, s);
                H.EndSpan(output);
                H.Tag(output, "br");
                H.BeginPlainHtmlTable(output);
                s.Tabulating = true;
            }
        }
        else
        {
            PlainLine(output, pl, line, lineColouring, mode, s);
        }
        F.WriteTo(output, "\n");
    }

    private void PlainLine(TextStream? output, ProgrammingLanguage? pl, TextStream line, TextStream lineColouring,
        int mode, TableState s)
    {
        if (s.LineCount > 1) H.Tag(output, "br");
        if (s.Tabulating)
        {
            EndTable(output);
            s.Tabulating = false;
        }
        var indentation = 0;
        int z = 0, spaces = 0;
        for (; z < Str.Len(line); z++)
        {
            if (Str.GetAt(line, z) == ' ')
            {
                spaces++;
                if (spaces == 4)
                {
                    indentation++;
                    spaces = 0;
                }
            }
            else if (Str.GetAt(line, z) == '\t')
            {
                indentation++;
                spaces = 0;
            }
            else
            {
                break;
            }
        }
        for (var n = 0; n < indentation; n++) F.WriteTo(output, "&nbsp;&nbsp;&nbsp;&nbsp;");
        SyntaxColouredCode(output, pl, line, lineColouring, z, Str.Len(line), mode);
    }

    private void EndTable(TextStream? output)
    {
        H.EndHtmlTable(output);
        H.BeginSpan(output, Str.Literal("indexdullblue"));
    }

    private void RenderProblems(TextStream? output, MarkdownItem md, int mode)
    {
        if ((mode & MdrMode.Tags) != 0) H.OpenWith(output, "div", "class=\"extract-problems\"");
        if ((mode & MdrMode.Tags) != 0) H.OpenTag(output, "blockquote");
        for (var k = 0; k < Str.Len(md.Stashed); k++)
            Renderer.Char(output, Str.GetAt(md.Stashed, k), mode);
        if ((mode & MdrMode.Tags) != 0) H.Close(output, "blockquote");
        if ((mode & MdrMode.Tags) != 0) H.Close(output, "div");
    }

    private void RenderOther(TextStream? output, MarkdownItem md, TextStream language, int mode)
    {
        ProgrammingLanguage? pl = null;
        if (Str.Len(language) > 0 && (mode & MdrMode.Tags) != 0)
            H.OpenWith(output, "div", "class=\"extract-%S\"", language);
        if ((mode & MdrMode.Tags) != 0) H.OpenTag(output, "pre");
        if (Str.Len(language) > 0)
        {
            if ((mode & MdrMode.Tags) != 0) H.OpenWith(output, "code", "class=\"language-%S\"", language);
            pl = lit.Languages.Find(null, language);
            if (pl is null) F.Log("Unable to find language <%S>\n", language);
        }
        else if ((mode & MdrMode.Tags) != 0)
        {
            H.OpenTag(output, "code");
        }

        Painter.ResetSyntaxColouring(lit.PainterState, pl);
        var line = Str.New();
        var lineColouring = Str.New();
        for (var k = 0; k < Str.Len(md.Stashed); k++)
        {
            if (Str.GetAt(md.Stashed, k) == '\n')
            {
                OtherLine(output, pl, line, lineColouring, mode);
                Str.Clear(line);
                Str.Clear(lineColouring);
            }
            else
            {
                var c = Str.GetAt(md.Stashed, k);
                if (c == '\t') F.WriteTo(line, "    ");
                else Streams.PutC(c, line);
            }
            if (k == Str.Len(md.Stashed) - 1 && Str.Len(line) > 0)
                OtherLine(output, pl, line, lineColouring, mode);
        }
        if ((mode & MdrMode.Tags) != 0) H.Close(output, "code");
        if ((mode & MdrMode.Tags) != 0) H.Close(output, "pre");
        if (Str.Len(language) > 0 && (mode & MdrMode.Tags) != 0) H.Close(output, "div");
    }

    private void OtherLine(TextStream? output, ProgrammingLanguage? pl, TextStream line, TextStream lineColouring, int mode)
    {
        if (pl is not null) Painter.SyntaxColour(lit.PainterState, pl, null, line, lineColouring, false, true);
        SyntaxColouredCode(output, pl, line, lineColouring, 0, Str.Len(line), mode);
        F.WriteTo(output, (mode & MdrMode.Tags) != 0 ? "<br>" : " ");
    }

    /// <summary>Upstream's <c>InformFlavouredMarkdown::syntax_coloured_code</c>.</summary>
    private void SyntaxColouredCode(TextStream? output, ProgrammingLanguage? pl, TextStream text, TextStream colouring,
        int from, int to, int mode)
    {
        uint currentCol = 0;
        for (var i = from; i < to; i++)
        {
            var c = Str.GetAt(text, i);
            var col = Str.GetAt(colouring, i);
            if (col != currentCol)
            {
                if (currentCol != 0) H.Close(output, "span");
                var spanClass = Painter.ColourClassname(pl, col);
                H.OpenWith(output, "span", "class=\"%S\"", spanClass);
                currentCol = col;
            }
            Renderer.Char(output, c, mode);
        }
        if (currentCol != 0) H.Close(output, "span");
    }
}
