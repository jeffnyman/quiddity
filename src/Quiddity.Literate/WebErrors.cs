// Ported from inweb, literate module: Chapter 2/Web Errors.w and Chapter 2/Web Indexing.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>An error or warning found in literate source (upstream's <c>ls_error</c>).</summary>
public sealed class LsError
{
    public bool IssuedAlready;
    public bool Warning;
    public LsLine? Line;
    public TextFilePosition Tfp = TextFiles.Nowhere();
    public TextStream Message = Str.New();
}

/// <summary>Errors in webs (upstream's <c>WebErrors::</c>).</summary>
public sealed class WebErrors(LiterateModule lit)
{
    private FoundationModule F => lit.Foundation;

    public void RecordAt(TextStream? message, LsLine? lst)
    {
        if (lst is null) throw new InternalErrorException("unlocated error");
        if (lst.OwningChunk is null) throw new InternalErrorException("error at line without chunk");
        RecordInUnit(message, lst, lst.OwningChunk.Owner.OwningUnit);
    }

    public void RecordWarningAt(TextStream? message, LsLine? lst)
    {
        if (lst is null) throw new InternalErrorException("unlocated warning");
        RecordWarningInUnit(message, lst, lst.OwningChunk!.Owner.OwningUnit);
    }

    public LsError RecordInUnit(TextStream? message, LsLine lst, LsUnit? lsu)
    {
        var error = new LsError
        {
            IssuedAlready = false,
            Warning = false,
            Message = Str.Duplicate(message),
            Tfp = lst.Origin.Clone(),
            Line = lst,
        };
        lsu ??= LiterateSource.UnitOfLine(lst);
        if (lsu is null) throw new InternalErrorException("unlocated error");
        lsu.Errors.Add(error);
        return error;
    }

    public static void RecordWarningInUnit(TextStream? message, LsLine lst, LsUnit lsu)
    {
        var error = new LsError
        {
            Warning = true,
            Message = Str.Duplicate(message),
            Tfp = lst.Origin.Clone(),
            Line = lst,
        };
        lsu.Errors.Add(error);
    }

    public void Write(TextStream? output, LsError error)
    {
        if (error.Warning) F.WriteTo(output, "tangle warning: ");
        else F.WriteTo(output, "tangle error: ");
        if (error.Tfp.TextFileFilename is not null)
            F.WriteTo(output, "%f, line %d: ", error.Tfp.TextFileFilename, error.Tfp.LineCount);
        F.WriteTo(output, "%S", error.Message);
    }

    public void IssueAt(TextStream? message, LsLine? lst)
    {
        if (lst is not null)
        {
            var error = RecordInUnit(message, lst, null);
            IssueRecorded(error);
        }
        else
        {
            F.Errors.InTextFileS(message, null);
        }
    }

    public void IssueRecorded(LsError error)
    {
        if (error.IssuedAlready) return;
        error.IssuedAlready = true;
        if (error.Warning)
        {
            var msg = Str.New();
            F.WriteTo(msg, "warning: %S", error.Message);
            F.Errors.InTextFileS(msg, error.Tfp);
        }
        else
        {
            F.Errors.InTextFileS(error.Message, error.Tfp);
        }
        if (error.Line is not null)
            F.WriteTo(F.StdErr, "%07d  %S\n", error.Tfp.LineCount, error.Line.Text);
    }

    public void IssueAllRecorded(LsWeb w)
    {
        foreach (var c in w.Chapters)
            foreach (var s in c.Sections)
                foreach (var error in s.LiterateSource.Errors)
                    IssueRecorded(error);
    }
}

/// <summary>An index entry made in a web (upstream's <c>ls_index_mark</c>).</summary>
public sealed class LsIndexMark
{
    public TextStream Text = Str.New();
    public int Style;
    public bool Important;
    public LsParagraph? At;
}

/// <summary>The index of a web (upstream's <c>ls_index</c>); lemmas are made only when weaving.</summary>
public sealed class LsIndex
{
    public List<LsIndexMark> AllMarks = [];
}

/// <summary>Indexing webs (upstream's <c>WebIndexing::</c>).</summary>
public sealed class WebIndexing(LiterateModule lit)
{
    public const int LiteralCharacterEvent = 14;
    public const int WebCommentStartEvent = 15;
    public const int WebCommentEndEvent = 16;
    public const int IndexStartEvent = 17;
    public const int ImportantIndexStartEvent = 18;
    public const int TtIndexStartEvent = 19;
    public const int ImportantTtIndexStartEvent = 20;
    public const int NsIndexStartEvent = 21;
    public const int ImportantNsIndexStartEvent = 22;
    public const int IndexEndEvent = 23;
    public const int ImportantIndexEndEvent = 24;
    public const int TtIndexEndEvent = 25;
    public const int ImportantTtIndexEndEvent = 26;
    public const int NsIndexEndEvent = 27;
    public const int ImportantNsIndexEndEvent = 28;

    public static LsIndexMark NewMark(TextStream? text, int style, bool important) =>
        new() { Text = Str.Duplicate(text), Style = style, Important = important, At = null };

    /// <summary>
    /// Copies <paramref name="line"/> to <paramref name="output"/>, removing any index entries
    /// (which are returned) if the notation has an indexing machine.
    /// </summary>
    public List<LsIndexMark>? IndexFromLine(TextStream output, TextStream? line, LsNotation ntn, ref TextStream? error)
    {
        List<LsIndexMark>? l = null;
        var controlText = Str.New();
        var machine = ntn.IndexingMachine;
        if (machine is not null)
        {
            FSM.ResetMachine(machine);
            var to = output;
            for (var i = 0; i < Str.Len(line); i++)
            {
                var c = Str.GetAt(line, i);
                Streams.PutC(c, to);
                var len = 0;
                var ev = FSM.CycleMachine(machine, c, ref len);
                switch (ev)
                {
                    case LiteralCharacterEvent:
                        Str.Truncate(output, Str.Len(output) - len);
                        lit.Foundation.WriteTo(output, "___inweb_protected___");
                        break;
                    case WebCommentStartEvent:
                    case IndexStartEvent:
                    case ImportantIndexStartEvent:
                    case TtIndexStartEvent:
                    case ImportantTtIndexStartEvent:
                    case NsIndexStartEvent:
                    case ImportantNsIndexStartEvent:
                        Str.Clear(controlText);
                        Str.Truncate(output, Str.Len(output) - len);
                        to = controlText;
                        break;
                    case IndexEndEvent:
                    case ImportantIndexEndEvent:
                    case TtIndexEndEvent:
                    case ImportantTtIndexEndEvent:
                    case NsIndexEndEvent:
                    case ImportantNsIndexEndEvent:
                        {
                            Str.Truncate(controlText, Str.Len(controlText) - len);
                            var ie = ev switch
                            {
                                IndexEndEvent => NewMark(controlText, 1, false),
                                ImportantIndexEndEvent => NewMark(controlText, 1, true),
                                TtIndexEndEvent => NewMark(controlText, 2, false),
                                ImportantTtIndexEndEvent => NewMark(controlText, 2, true),
                                NsIndexEndEvent => NewMark(controlText, 3, false),
                                _ => NewMark(controlText, 3, true),
                            };
                            l ??= [];
                            l.Add(ie);
                            to = output;
                            break;
                        }
                    case WebCommentEndEvent:
                        to = output;
                        break;
                }
            }
            var final = FSM.LastNonintermediateState(machine);
            if (Str.Ne(final.Mnemonic, Str.Literal("unindexed")))
                error = Str.Literal("line contains incomplete index entry");
        }
        else
        {
            Str.Copy(output, line);
        }
        return l;
    }

    public static LsIndex NewIndex() => new();

    public static void IndexFunctionAt(TextStream? fn, LsParagraph? at) => IndexLemmaAt("functions > ", fn, at);

    public static void IndexStructureAt(TextStream? str, LsParagraph? at) => IndexLemmaAt("structures > ", str, at);

    private static void IndexLemmaAt(string prefix, TextStream? name, LsParagraph? at)
    {
        var lemma = Str.New();
        Str.Concatenate(lemma, Str.Literal(prefix));
        Str.Concatenate(lemma, name);
        var w = at?.OwningUnit?.Context;
        if (w is not null)
        {
            var ie = NewMark(lemma, 2, true);
            ie.At = at;
            w.Index.AllMarks.Add(ie);
        }
    }

    public static void IndexAt(LsIndexMark ie, LsParagraph? at)
    {
        var w = at?.OwningUnit?.Context;
        if (w is not null)
        {
            ie.At = at;
            w.Index.AllMarks.Add(ie);
        }
    }
}
