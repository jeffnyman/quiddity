// Ported from intest: Chapter 3/Skeins.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Intest;

/// <summary>The formats a skein can be read from (upstream's <c>*_SKF</c> values).</summary>
public enum SkeinFormat
{
    /// <summary>The Inform 7 compiler's console output, with its problem messages.</summary>
    I7Output = 1,

    /// <summary>The Inform 6 compiler's console output.</summary>
    I6Output,

    /// <summary>A transcript from either dumb-frotz or dumb-glulxe, told apart by its first line.</summary>
    Generic,

    /// <summary>A transcript from dumb-frotz, indented by two spaces.</summary>
    DumbFrotz,

    /// <summary>A transcript from dumb-glulxe.</summary>
    DumbGlulxe,

    /// <summary>The XML of an Inform project's Skein file.</summary>
    I7Skein,

    /// <summary>Plain text, a node to a line.</summary>
    Plain,
}

/// <summary>
/// A node of a skein (upstream's <c>skein</c>): a piece of text, with a label saying
/// what it is, such as a line number or "reply to "take ball"". intest's skeins are
/// not trees but trunks, so each node has only the one after it.
/// </summary>
public sealed class SkeinNode
{
    public SkeinFormat FromFormat { get; init; }

    /// <summary>The text of what happened.</summary>
    public TextStream Text { get; internal set; } = Str.New();

    /// <summary>The label, unless the node is labelled by <see cref="LineCountLabel"/>.</summary>
    public TextStream? Label { get; init; }

    /// <summary>The line number labelling the node, or -1 if it has a <see cref="Label"/>.</summary>
    public int LineCountLabel { get; init; }

    /// <summary>The next node.</summary>
    public SkeinNode? Down { get; internal set; }

    /// <summary>The nodes from this one on.</summary>
    public IEnumerable<SkeinNode> Trunk()
    {
        for (var n = this; n is not null; n = n.Down) yield return n;
    }
}

/// <summary>
/// Building skeins from transcripts, problem output and plain text, and comparing two
/// of them, node by node, as intest judges a test's actual output against its blessed
/// ideal (upstream's <c>Skeins::</c>).
/// </summary>
public sealed class Skeins(FoundationModule f, Differ differ)
{
    /// <summary>At most this many discrepancies are reported by a comparison.</summary>
    public const int MaxCompareErrorsReported = 10;

    /// <summary>Writes a node's label (upstream's <c>%k</c>).</summary>
    public void WriteNodeLabel(TextStream? output, SkeinNode? a)
    {
        if (a is null) f.WriteTo(output, "<null-node>");
        else if (a.LineCountLabel >= 0) f.WriteTo(output, "line %d", a.LineCountLabel);
        else f.WriteTo(output, "%S", a.Label);
    }

    // ------------------------------------------------------------------------
    // Stringing skeins together

    public SkeinNode? FromI7Problems(Filename file, bool cle) => Read(file, SkeinFormat.I7Output, cle, null, false);

    public SkeinNode? FromI6ConsoleOutput(Filename file) => Read(file, SkeinFormat.I6Output, false, null, false);

    public SkeinNode? FromTranscript(Filename file, bool cle) => Read(file, SkeinFormat.Generic, cle, null, false);

    public SkeinNode? FromZTranscript(Filename file, bool cle) => Read(file, SkeinFormat.DumbFrotz, cle, null, false);

    public SkeinNode? FromGTranscript(Filename file, bool cle) => Read(file, SkeinFormat.DumbGlulxe, cle, null, false);

    public SkeinNode? FromI7Skein(Filename file, TextStream? seek, bool actual) =>
        Read(file, SkeinFormat.I7Skein, false, seek, actual);

    public SkeinNode? FromPlainText(Filename file) => Read(file, SkeinFormat.Plain, false, null, false);

    /// <summary>A skein read from a file, which must exist.</summary>
    public SkeinNode? Read(Filename file, SkeinFormat format, bool cle, TextStream? seek, bool actual)
    {
        var sks = new State(format, cle, seek, actual);
        TextFiles.Read(f, file, false, "can't open problems transcript", true, Assistant, null, sks);
        if (sks.WritingTo is not null) Flush(sks);
        return sks.Root;
    }

    /// <summary>A skein read from the contents of a file, given as bytes.</summary>
    public SkeinNode? Read(byte[] contents, SkeinFormat format, bool cle = false, TextStream? seek = null, bool actual = false)
    {
        var sks = new State(format, cle, seek, actual);
        TextFiles.Read(contents, false, Assistant, null, sks);
        if (sks.WritingTo is not null) Flush(sks);
        return sks.Root;
    }

    private sealed class State(SkeinFormat format, bool cle, TextStream? seek, bool actual)
    {
        public SkeinNode? Root;
        public SkeinNode? Tendril;
        public SkeinNode? WritingTo;
        public SkeinFormat DetectedFormat = format;
        public readonly TextStream TurnBuffer = Str.New();
        public readonly bool DoubleStarred = cle;
        public readonly TextStream? NodeToSeek = seek;
        public readonly TextStream CurrentNode = Str.New();
        public readonly TextStream NextLabel = Str.New();
        public readonly bool ActualFlag = actual;
    }

    /// <summary>The first characters of a text, padded with zeros (upstream's <c>Str::copy_to_wide_string</c> into a buffer of 6).</summary>
    private static uint[] Lookahead(TextStream? text)
    {
        var la = new uint[6];
        for (var i = 0; i < 5 && i < Str.Len(text); i++) la[i] = Str.GetAt(text, i);
        return la;
    }

    private void Assistant(TextStream lineText, TextFilePosition tfp, State sks)
    {
        // Autodetect the interpreter which produced a generic transcript: dumb-frotz
        // indents everything by two spaces, and dumb-glulxe does not
        if (sks.DetectedFormat == SkeinFormat.Generic && Str.Len(lineText) > 0)
            sks.DetectedFormat = Str.GetAt(lineText, 0) == ' ' && Str.GetAt(lineText, 1) == ' '
                ? SkeinFormat.DumbFrotz : SkeinFormat.DumbGlulxe;

        // Skip the first line of a Frotz transcript, a plain text form of the status line
        if (tfp.LineCount == 0 && sks.DetectedFormat == SkeinFormat.DumbFrotz) return;

        var transcribe = sks.DetectedFormat switch
        {
            SkeinFormat.Plain => ReadPlain(lineText, tfp, sks),
            SkeinFormat.I7Skein => ReadXml(lineText, tfp, sks),
            SkeinFormat.I7Output => ReadI7Output(lineText, sks),
            SkeinFormat.I6Output => ReadI6Output(lineText, sks),
            SkeinFormat.DumbFrotz => ReadFrotz(lineText, tfp, sks),
            SkeinFormat.DumbGlulxe => ReadGlulxe(lineText, sks),
            _ => true,
        };
        if (!transcribe) return;

        if (sks.WritingTo is not null)
        {
            // We lose the redundant two-space indentation of a dumb-frotz transcript
            if (sks.DetectedFormat == SkeinFormat.DumbFrotz)
            {
                Str.DeleteFirstCharacter(lineText);
                Str.DeleteFirstCharacter(lineText);
            }
            if (sks.DetectedFormat == SkeinFormat.I7Skein) RemoveXmlEscapes(sks.TurnBuffer, lineText);
            else Str.Concatenate(sks.TurnBuffer, lineText);
            Streams.PutC('\n', sks.TurnBuffer);
        }
    }

    /// <summary>A node to a line; differences in thread number (<c>/T12/</c>) are forgiven.</summary>
    private bool ReadPlain(TextStream lineText, TextFilePosition tfp, State sks)
    {
        NewNode(sks, tfp.LineCount + 1, null, sks.DetectedFormat);
        var mr = new MatchResults();
        while (Regexp.Match(mr, lineText, "(%c*?)[/\\]T%d+[/\\](%c*)"))
        {
            Str.Clear(lineText);
            f.WriteTo(lineText, "Txx/%S", mr.Exp[1]);
        }
        return true;
    }

    /// <summary>
    /// Just enough of a reader to scrape the text out of a Skein file. As upstream, a line
    /// is first split so that each tag is a line of its own; and, as upstream, the text of
    /// a line is unescaped by <see cref="RemoveXmlEscapes"/>.
    /// </summary>
    private bool ReadXml(TextStream lineText, TextFilePosition tfp, State sks)
    {
        var l = Str.Len(lineText);
        // Nefariously force a line break before any tag opener
        for (var i = 1; i < l; i++)
            if (Str.GetAt(lineText, i) == '<')
            {
                var front = Str.New();
                var back = Str.New();
                Str.Copy(front, lineText);
                Str.Truncate(front, i);
                Assistant(front, tfp, sks);
                Str.CopyTail(back, lineText, i);
                Assistant(back, tfp, sks);
                return false;
            }
        // Nefariously make a short tag its own line
        if (Str.GetFirstChar(lineText) == '<')
            for (var i = 1; i < l - 1; i++)
                if (Str.GetAt(lineText, i) == '>')
                {
                    var front = Str.New();
                    var back = Str.New();
                    Str.Copy(front, lineText);
                    Str.Truncate(front, i + 1);
                    Assistant(front, tfp, sks);
                    Str.CopyTail(back, lineText, i + 1);
                    Assistant(back, tfp, sks);
                    return false;
                }

        var mr = new MatchResults();
        if (Regexp.Match(mr, lineText, "<item nodeId=\"(%c*)\">")) Str.Copy(sks.CurrentNode, mr.Exp[0]);
        if (Str.EqWideString(lineText, "</item>")) Str.Clear(sks.CurrentNode);

        if (Str.Len(sks.NodeToSeek) == 0 || Str.Eq(sks.NodeToSeek, sks.CurrentNode))
        {
            // We want this node
            if (Regexp.Match(mr, lineText, "<command %c*>")) Str.PutAt(sks.NextLabel, 0, 1);
            if (Regexp.Match(mr, lineText, "<result %c*>") && sks.ActualFlag)
            {
                NewNode(sks, -1, sks.NextLabel, sks.DetectedFormat);
                return false;
            }
            if (Regexp.Match(mr, lineText, "<commentary %c*>") && !sks.ActualFlag)
            {
                NewNode(sks, -1, sks.NextLabel, sks.DetectedFormat);
                return false;
            }
            if (Regexp.Match(mr, lineText, "</result%c*>") || Regexp.Match(mr, lineText, "</commentary%c*>"))
            {
                if (sks.WritingTo is not null) Flush(sks);
                sks.WritingTo = null;
                return false;
            }
            if (Str.GetFirstChar(lineText) != '<' && Str.GetAt(sks.NextLabel, 0) == 1)
            {
                Str.Clear(sks.NextLabel);
                RemoveXmlEscapes(sks.NextLabel, lineText);
            }
        }
        return true;
    }

    /// <summary>
    /// Problem messages, each a node labelled by the problem's name from its
    /// <c>Problem__</c> line; <c>Offending filename</c> lines are ignored.
    /// </summary>
    private bool ReadI7Output(TextStream lineText, State sks)
    {
        var mr = new MatchResults();
        if (Regexp.Match(mr, lineText, "Inform 7 has finished%c*"))
        {
            if (sks.WritingTo is not null) Flush(sks);
            sks.WritingTo = null;
            return false;
        }
        if (Regexp.Match(mr, lineText, "%c*Offending filename%c*")) return false;
        if (Regexp.Match(mr, lineText, "Problem__ (%c*)"))
        {
            NewNode(sks, -1, mr.Exp[0], sks.DetectedFormat);
            return false;
        }
        return true;
    }

    /// <summary>
    /// Inform 6's console output. As upstream, no node is ever begun for it, so its skein
    /// is empty, and any two such outputs match.
    /// </summary>
    private bool ReadI6Output(TextStream lineText, State sks)
    {
        var mr = new MatchResults();
        if (Regexp.Match(mr, lineText, "Inform %C%C%C%C (%C+ %C+ %C%C%C%C)"))
        {
            if (sks.WritingTo is not null) Flush(sks);
            sks.WritingTo = null;
            return false;
        }
        if (Regexp.Match(mr, lineText, "(%c*) %(%C+ seconds%) *"))
        {
            Str.Clear(lineText);
            f.WriteTo(lineText, "%S", mr.Exp[0]);
        }
        return true;
    }

    private bool ReadFrotz(TextStream lineText, TextFilePosition tfp, State sks)
    {
        var la = Lookahead(lineText);
        if (tfp.LineCount == 1 && la[0] == 0) return false;
        if (tfp.LineCount == 2 && la[0] == 'E' && la[1] == 'O' && la[2] == 'T' && la[3] == 0) return false;

        if (sks.WritingTo is null) NewNode(sks, -1, Str.Literal("opening text"), sks.DetectedFormat);

        if (la[0] == '>') return false;

        var mr = new MatchResults();
        if (Regexp.Match(mr, lineText, " %[quitting the game%]%c*")) return false;

        if (la[0] == ' ' && la[1] == ' ' && la[2] == '>' && la[3] == '[' &&
            Regexp.Match(mr, lineText, "%c%c%c%c%d+%] (%c+)"))
        {
            NewNode(sks, -1, ReplyTo(mr.Exp[0]), sks.DetectedFormat);
            return false;
        }
        if (la[0] == ' ' && la[1] == ' ' && la[2] == '*' && la[3] == '*' && la[4] == ' ')
        {
            var tail = Str.New();
            Str.CopyTail(tail, lineText, 5);
            NewNode(sks, -1, ReplyTo(tail), sks.DetectedFormat);
            return false;
        }
        return true;
    }

    private bool ReadGlulxe(TextStream lineText, State sks)
    {
        var la = Lookahead(lineText);
        if (sks.WritingTo is null) NewNode(sks, -1, Str.Literal("opening text"), sks.DetectedFormat);

        var mr = new MatchResults();
        if (Regexp.Match(mr, lineText, ">Are you sure you want to quit?%c*")) return false;

        // As upstream, the line is kept as part of the node
        if (Regexp.Match(mr, lineText, ">%(Testing.%)%c*")) return true;

        if (la[0] == '>' && la[1] == '[' && Regexp.Match(mr, lineText, "%c%c%d+%] (%c+)"))
        {
            NewNode(sks, -1, ReplyTo(mr.Exp[0]), sks.DetectedFormat);
            return false;
        }
        if (sks.DoubleStarred && la[0] == '*' && la[1] == '*' && la[2] == ' ')
        {
            var tail = Str.New();
            Str.CopyTail(tail, lineText, 3);
            NewNode(sks, -1, ReplyTo(tail), sks.DetectedFormat);
            return false;
        }
        return true;
    }

    private TextStream ReplyTo(TextStream? command)
    {
        var label = Str.New();
        f.WriteTo(label, "reply to \"%S\"", command);
        return label;
    }

    /// <summary>
    /// Removes the XML escapes for <c>&lt;</c>, <c>&gt;</c> and <c>&amp;</c>. As upstream,
    /// each character is decided by the start of the text rather than by the character
    /// itself, so that, for example, <c>Taken.</c> becomes <c>TTTTTT</c>: intest reads its
    /// Skein files this way, and the port reproduces it.
    /// </summary>
    public static void RemoveXmlEscapes(TextStream? output, TextStream? text)
    {
        var l = Str.Len(text);
        for (var i = 0; i < l; i++)
        {
            var la = Lookahead(text);
            if (la[0] == '&' && la[1] == 'l' && la[2] == 't' && la[3] == ';')
            {
                Streams.PutC('<', output);
                i += 3;
            }
            else if (la[0] == '&' && la[1] == 'g' && la[2] == 't' && la[3] == ';')
            {
                Streams.PutC('>', output);
                i += 3;
            }
            else if (la[0] == '&' && la[1] == 'a' && la[2] == 'm' && la[3] == 'p' && la[4] == ';')
            {
                Streams.PutC('&', output);
                i += 4;
            }
            else Streams.PutC(la[0], output);
        }
    }

    private static void NewNode(State sks, int ln, TextStream? label, SkeinFormat format)
    {
        var node = new SkeinNode
        {
            LineCountLabel = ln,
            Label = ln < 0 ? Str.Duplicate(label) : null,
            FromFormat = format,
        };
        if (sks.WritingTo is not null) Flush(sks);
        sks.WritingTo = node;
        if (sks.Root is null) sks.Root = node;
        else sks.Tendril!.Down = node;
        sks.Tendril = node;
    }

    private static void Flush(State sks)
    {
        if (sks.WritingTo is null) return;
        sks.WritingTo.Text = Str.Duplicate(sks.TurnBuffer);
        Str.Clear(sks.TurnBuffer);
    }

    // ------------------------------------------------------------------------
    // Matching skeins

    /// <summary>
    /// Compares an actual skein with an ideal one, reporting each discrepancy (up to
    /// <see cref="MaxCompareErrorsReported"/>); returns 1 if there were any, 0 if not. To
    /// match, the two must have the same number of nodes, and each pair the same label and
    /// text, as the <see cref="Differ"/> judges it.
    /// </summary>
    public int Compare(TextStream? output, SkeinNode? a, SkeinNode? i, bool problems,
        bool allowPlatformVariance, bool asHtml)
    {
        int count = 1, errorCount = 0;
        var thing = "problem";
        if (!problems)
        {
            count = 0;
            thing = "turn";
        }
        while ((a is not null || i is not null) && errorCount < MaxCompareErrorsReported)
        {
            if (a is not null && i is not null)
            {
                var sameLabel = (a.LineCountLabel >= 0 && a.LineCountLabel >= i.LineCountLabel) ||
                                (a.Label is not null && i.Label is not null && Str.Eq(a.Label, i.Label));
                if (sameLabel)
                {
                    if (Str.Ne(a.Text, i.Text))
                    {
                        var dr = differ.Diff(i.Text, a.Text, allowPlatformVariance);
                        if (dr.Edits.Count > 0)
                        {
                            OpenError(output, asHtml);
                            if (a.FromFormat == SkeinFormat.Plain)
                            {
                                f.WriteTo(output, "Discrepancy at ");
                                WriteNodeLabel(output, a);
                                f.WriteTo(output, ":\n");
                            }
                            else
                            {
                                f.WriteTo(output, "Discrepancy on %s %d (", thing, count);
                                WriteNodeLabel(output, a);
                                f.WriteTo(output, "):\n");
                            }
                            CloseError(output, asHtml);
                            if (asHtml) differ.PrintResultsAsHtml(output, dr, a.Text);
                            else
                            {
                                Streams.Indent(output);
                                differ.PrintResults(output, dr, a.Text);
                                Streams.Outdent(output);
                            }
                            errorCount++;
                        }
                    }
                    count++;
                    a = a.Down;
                    i = i.Down;
                }
                else
                {
                    OpenError(output, asHtml);
                    f.WriteTo(output, "Unexpected %s %d (", thing, count++);
                    WriteNodeLabel(output, a);
                    f.WriteTo(output, " not ");
                    WriteNodeLabel(output, i);
                    f.WriteTo(output, "):\n");
                    CloseError(output, asHtml);
                    ShowFragment(output, a.Text, asHtml);
                    a = a.Down;
                    errorCount++;
                }
                continue;
            }
            if (a is not null)
            {
                OpenError(output, asHtml);
                if (a.FromFormat == SkeinFormat.Plain)
                {
                    f.WriteTo(output, "Extra ");
                    WriteNodeLabel(output, a);
                    f.WriteTo(output, ":\n");
                }
                else
                {
                    f.WriteTo(output, "Unexpected %s %d (", thing, count++);
                    WriteNodeLabel(output, a);
                    f.WriteTo(output, "):\n");
                }
                CloseError(output, asHtml);
                ShowFragment(output, a.Text, asHtml);
                a = a.Down;
                errorCount++;
                continue;
            }
            OpenError(output, asHtml);
            if (i!.FromFormat == SkeinFormat.Plain)
            {
                f.WriteTo(output, "Missing ");
                WriteNodeLabel(output, i);
                f.WriteTo(output, ":\n");
            }
            else
            {
                f.WriteTo(output, "Missing %s (", thing);
                WriteNodeLabel(output, i);
                f.WriteTo(output, "):\n");
            }
            CloseError(output, asHtml);
            ShowFragment(output, i.Text, asHtml);
            i = i.Down;
            errorCount++;
        }
        if (errorCount >= MaxCompareErrorsReported)
        {
            OpenError(output, asHtml);
            f.WriteTo(output, "...and so on (stopped reading after %d errors)\n", MaxCompareErrorsReported);
            CloseError(output, asHtml);
        }
        return errorCount > 0 ? 1 : 0;
    }

    private void OpenError(TextStream? output, bool asHtml)
    {
        if (asHtml) f.Html.OpenWith(output, "p", "class=\"skeinerror\"");
    }

    private void CloseError(TextStream? output, bool asHtml)
    {
        if (asHtml) f.Html.Close(output, "p");
    }

    /// <summary>Shows the text of a node.</summary>
    public void ShowFragment(TextStream? output, TextStream? what, bool asHtml)
    {
        if (asHtml)
        {
            var chunk = Str.New();
            f.WriteTo(chunk, "%S", what);
            if (Str.GetLastChar(chunk) == '\n') Str.DeleteLastCharacter(chunk);
            f.Html.OpenWith(output, "p", "class=\"node\"");
            differ.PrintFragmentAsHtml(output, chunk);
            f.Html.Close(output, "p");
        }
        else f.WriteTo(output, "%S", what);
    }

    /// <summary>
    /// intest's <c>-test-skein</c>: the differences between what a node of a Skein file
    /// said and what was blessed for it, as HTML.
    /// </summary>
    public void TestI7Skein(TextStream? output, Filename file, TextStream? nodeId)
    {
        var a = FromI7Skein(file, nodeId, true);
        var i = FromI7Skein(file, nodeId, false);
        var dr = differ.Diff(i?.Text, a?.Text, false);
        differ.PrintResultsAsHtml(output, dr, a?.Text);
    }
}
