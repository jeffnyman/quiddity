// Ported from inweb, literate module: Chapter 2/Code Excerpts.w and Chapter 2/Holon Syntax.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>A code excerpt divided into splices (upstream's <c>ls_code_excerpt</c>).</summary>
public sealed class LsCodeExcerpt
{
    public List<HolonSplice> SpliceList = [];
}

/// <summary>A piece of a code excerpt (upstream's <c>holon_splice</c>).</summary>
public sealed class HolonSplice
{
    public int Type;
    public LsHolon? Expansion;
    public TextStream?[] Texts = new TextStream?[3];
    public MarkdownItem? CommentAsMarkdown;
    public LsLine? Line;
}

/// <summary>A cached scanner for code in one notation and language (upstream's <c>ls_holon_scanner</c>).</summary>
public sealed class LsHolonScanner
{
    public LsNotation Ntn = null!;
    public ProgrammingLanguage? Pl;
    public FiniteStateMachine Machine = null!;
}

/// <summary>Dividing code into splices (upstream's <c>CodeExcerpts::</c> and <c>HolonSyntax::</c>).</summary>
public sealed class CodeExcerpts(LiterateModule lit)
{
    public const int CodeSplice = 1;
    public const int ExpansionSplice = 2;
    public const int FileExpansionSplice = 3;
    public const int CommandSplice = 4;
    public const int VerbatimSplice = 5;
    public const int CommentSplice = 6;

    public const int NameStartEvent = 3;
    public const int NameEndEvent = 4;
    public const int FileNameStartEvent = 5;
    public const int FileNameEndEvent = 6;
    public const int VerbatimStartEvent = 7;
    public const int VerbatimEndEvent = 8;
    public const int CommandStartEvent = 9;
    public const int CommandEndEvent = 10;
    public const int CommentStartEvent = 11;
    public const int CommentEndEvent = 12;
    public const int LineCommentEndEvent = 13;

    private readonly List<LsHolonScanner> scanners = [];

    private FoundationModule F => lit.Foundation;

    public static LsCodeExcerpt New() => new();

    public static HolonSplice NewSplice(LsCodeExcerpt ex, LsLine? lst, int type)
    {
        var hs = new HolonSplice { Type = type, Line = lst };
        ex.SpliceList.Add(hs);
        return hs;
    }

    public static HolonSplice NewCodeSplice(LsCodeExcerpt ex, LsLine? lst, TextStream? text, int from, int to)
    {
        var hs = NewSplice(ex, lst, CodeSplice);
        hs.Texts[0] = Str.New();
        for (var i = from; i <= to; i++) Streams.PutC(Str.GetAt(text, i), hs.Texts[0]);
        return hs;
    }

    public static TextStream? LineCode(LsLine lst) => lst.Classification.Operand1;

    public static LsCodeExcerpt FromIlliterateUncommentedCode(TextStream? raw, LsLine? reference)
    {
        var ex = New();
        var hs = NewSplice(ex, reference, CodeSplice);
        hs.Texts[0] = Str.Duplicate(raw);
        return ex;
    }

    /// <summary>The state of a parse of a code excerpt, kept between lines.</summary>
    private sealed class ParseState
    {
        public required LsCodeExcerpt Ex;
        public required LsHolonNamespace Ns;
        public required LsNotation Ntn;
        public required FiniteStateMachine Machine;
        public TextStream Name = Str.New();
        public TextStream Command = Str.New();
        public TextStream Comment = Str.New();
        public TextStream PreCommentCode = Str.New();
        public LsLine? PreCommentLst;
        public int PreCommentFrom;
        public int PreCommentTo = -1;
        public int From;
        public int To = -1;
        public TextStream? RecordingTo;
        public TextStream? CommentOpen;
        public TextStream? CommentClose;
    }

    public void Parse(LsHolonNamespace ns, LsCodeExcerpt ex, LsLine? lst, TextStream? fromText,
        LsNotation ntn, ProgrammingLanguage? pl)
    {
        var machine = HolonSyntaxGet(ntn, pl);
        FSM.ResetMachine(machine);
        var st = new ParseState { Ex = ex, Ns = ns, Ntn = ntn, Machine = machine };
        LsLine? lastLine = lst;
        if (fromText is null)
        {
            for (; lst is not null; lst = lst.NextLine)
            {
                fromText = LineCode(lst);
                ProcessLine(st, lst, fromText);
                lastLine = lst;
            }
        }
        else if (lst is not null)
        {
            var firstLine = lst;
            for (; lst is not null; lst = lst.NextLine)
            {
                if (lst != firstLine) fromText = LineCode(lst);
                ProcessLine(st, lst, fromText);
                lastLine = lst;
            }
        }
        else
        {
            ProcessLine(st, lst, fromText);
        }
        var final = FSM.LastNonintermediateState(machine);
        if (Str.Eq(final.Mnemonic, Str.Literal("string")))
            lit.WebErrors.RecordAt(Str.Literal("code excerpt ends with string literal open"), lastLine);
        if (Str.Eq(final.Mnemonic, Str.Literal("character")))
            lit.WebErrors.RecordAt(Str.Literal("code excerpt ends with character literal open"), lastLine);
        if (Str.Eq(final.Mnemonic, Str.Literal("multi-line-comment")))
            lit.WebErrors.RecordAt(Str.Literal("code excerpt ends with comment open"), lastLine);
        foreach (var hs in ex.SpliceList)
            if (hs.Type == CodeSplice)
                lit.WebNotation.Postprocess(hs.Texts[0], ntn);
    }

    private void ProcessLine(ParseState st, LsLine? lst, TextStream? fromText)
    {
        st.From = 0;
        st.To = -1;
        int i;
        for (i = 0; i < Str.Len(fromText); i++)
            ProcessCharacter(st, lst, fromText, Str.GetAt(fromText, i), i);
        ProcessCharacter(st, lst, fromText, '\n', i);
        st.To = Str.Len(fromText) - 1;
        if ((st.To >= st.From) || ((st.From == 0) && (st.To == -1) && (lst!.NextLine is not null)))
        {
            var current = FSM.LastNonintermediateState(st.Machine);
            if (Str.Ne(current.Mnemonic, Str.Literal("multi-line-comment")) &&
                Str.Ne(current.Mnemonic, Str.Literal("holon")) &&
                Str.Ne(current.Mnemonic, Str.Literal("file-holon")))
                NewCodeSplice(st.Ex, lst, fromText, st.From, st.To);
        }
    }

    private static void FlushCode(ParseState st, LsLine? lst, TextStream? fromText)
    {
        if (st.To >= st.From) NewCodeSplice(st.Ex, lst, fromText, st.From, st.To);
        st.From = st.To + 1;
        st.To = -1;
    }

    private static void FlushExpansion(ParseState st, LsLine? lst)
    {
        if (st.To >= st.From)
        {
            var hs = NewSplice(st.Ex, lst, ExpansionSplice);
            hs.Texts[0] = Str.Duplicate(st.Name);
            if (Holons.Abbreviated(st.Name) == false)
            {
                var sanitised = Str.New();
                Holons.SanitiseName(sanitised, st.Name);
                Holons.AddUnToNamespace(sanitised, null, st.Ns);
            }
        }
        st.From = st.To + 1;
        st.To = -1;
    }

    private static void FlushCommand(ParseState st, LsLine? lst, int type)
    {
        if (st.To >= st.From)
        {
            var hs = NewSplice(st.Ex, lst, type);
            hs.Texts[0] = Str.Duplicate(st.Command);
        }
        st.From = st.To + 1;
        st.To = -1;
    }

    private void ProcessCharacter(ParseState st, LsLine? lst, TextStream? fromText, uint c, int i)
    {
        var n = 0;
        var ev = FSM.CycleMachine(st.Machine, c, ref n);
        if (st.RecordingTo is not null) Streams.PutC(c, st.RecordingTo);
        var ntn = st.Ntn;
        switch (ev)
        {
            case NameStartEvent:
                Str.Clear(st.Name);
                st.To = i - Str.Len(WebNotation.Left(ntn, WebNotation.NamedHolonsMarker));
                st.RecordingTo = st.Name;
                break;
            case NameEndEvent:
                {
                    st.RecordingTo = null;
                    var excess = Str.Len(WebNotation.Right(ntn, WebNotation.NamedHolonsMarker));
                    Str.Truncate(st.Name, Str.Len(st.Name) - excess);
                    FlushCode(st, lst, fromText);
                    st.To = i;
                    FlushExpansion(st, lst);
                    break;
                }
            case FileNameStartEvent:
                Str.Clear(st.Name);
                st.To = i - Str.Len(WebNotation.Left(ntn, WebNotation.FileNamedHolonsMarker));
                st.RecordingTo = st.Name;
                break;
            case FileNameEndEvent:
                {
                    st.RecordingTo = null;
                    var excess = Str.Len(WebNotation.Right(ntn, WebNotation.FileNamedHolonsMarker));
                    Str.Truncate(st.Name, Str.Len(st.Name) - excess);
                    FlushCode(st, lst, fromText);
                    st.To = i;
                    FlushExpansion(st, lst);
                    break;
                }
            case CommandStartEvent:
                Str.Clear(st.Command);
                st.To = i - Str.Len(WebNotation.Left(ntn, WebNotation.MetadataInStringsMarker));
                st.RecordingTo = st.Command;
                break;
            case CommandEndEvent:
                {
                    st.RecordingTo = null;
                    FlushCode(st, lst, fromText);
                    var excess = Str.Len(WebNotation.Right(ntn, WebNotation.MetadataInStringsMarker));
                    Str.Truncate(st.Command, Str.Len(st.Command) - excess);
                    st.To = i;
                    FlushCommand(st, lst, CommandSplice);
                    break;
                }
            case VerbatimStartEvent:
                Str.Clear(st.Command);
                st.To = i - Str.Len(WebNotation.Left(ntn, WebNotation.VerbatimCodeMarker));
                st.RecordingTo = st.Command;
                break;
            case VerbatimEndEvent:
                {
                    st.RecordingTo = null;
                    FlushCode(st, lst, fromText);
                    var excess = Str.Len(WebNotation.Right(ntn, WebNotation.VerbatimCodeMarker));
                    Str.Truncate(st.Command, Str.Len(st.Command) - excess);
                    st.To = i;
                    FlushCommand(st, lst, VerbatimSplice);
                    break;
                }
            case CommentStartEvent:
                Str.Clear(st.Comment);
                st.To = i - n;
                st.RecordingTo = st.Comment;
                Str.Clear(st.PreCommentCode);
                F.WriteTo(st.PreCommentCode, "%S", fromText);
                st.PreCommentLst = lst;
                st.PreCommentFrom = st.From;
                st.PreCommentTo = st.To;
                st.CommentOpen = Str.New();
                for (var j = st.To + 1; j <= i; j++) Streams.PutC(Str.GetAt(fromText, j), st.CommentOpen);
                break;
            case CommentEndEvent:
            case LineCommentEndEvent:
                {
                    st.RecordingTo = null;
                    if (st.PreCommentTo >= st.PreCommentFrom)
                        NewCodeSplice(st.Ex, st.PreCommentLst, st.PreCommentCode, st.PreCommentFrom, st.PreCommentTo);
                    st.From = st.To + 1;
                    st.To = -1;
                    st.CommentClose = Str.New();
                    if (ev == CommentEndEvent)
                    {
                        for (var j = Str.Len(st.Comment) - n; j < Str.Len(st.Comment); j++)
                            Streams.PutC(Str.GetAt(st.Comment, j), st.CommentClose);
                    }
                    else
                    {
                        n = 1;
                    }
                    Str.Truncate(st.Comment, Str.Len(st.Comment) - n);
                    st.To = i;
                    if (st.To >= st.From)
                    {
                        var hs = NewSplice(st.Ex, lst, CommentSplice);
                        hs.Texts[0] = Str.Duplicate(st.Comment);
                        hs.Texts[1] = Str.Duplicate(st.CommentOpen);
                        hs.Texts[2] = Str.Duplicate(st.CommentClose);
                    }
                    st.From = st.To + 1;
                    st.To = -1;
                    break;
                }
        }
    }

    /// <summary>Upstream's <c>HolonSyntax::get</c>: the scanner for code in a notation and language.</summary>
    public FiniteStateMachine HolonSyntaxGet(LsNotation ntn, ProgrammingLanguage? pl)
    {
        foreach (var existing in scanners)
            if ((existing.Ntn == ntn) && (existing.Pl == pl))
                return existing.Machine;

        var sc = new LsHolonScanner { Ntn = ntn, Pl = pl };
        scanners.Add(sc);
        var codeState = FSM.NewState(F, Str.Literal("code"));
        if ((pl is not null) && (Str.Len(pl.WholeLineComment) > 0))
        {
            var whitespaceAtLineStartState = FSM.NewState(F, Str.Literal("whitespace"));
            sc.Machine = FSM.NewMachine(whitespaceAtLineStartState);
            FSM.AddEntryTransition(codeState, '\n', whitespaceAtLineStartState);
            FSM.AddTransition(codeState, '\n', whitespaceAtLineStartState);
            FSM.AddTransition(whitespaceAtLineStartState, ' ', whitespaceAtLineStartState);
            FSM.AddTransition(whitespaceAtLineStartState, '\t', whitespaceAtLineStartState);
            FSM.AddTransitionWithEvent(whitespaceAtLineStartState, 0, codeState, FSM.AgainFsmEvent);
        }
        else
        {
            sc.Machine = FSM.NewMachine(codeState);
        }
        if (pl is not null)
        {
            if (Str.Len(pl.LineComment) > 0)
            {
                var lcState = FSM.NewState(F, Str.Literal("line-comment"));
                FSM.AddTransitionSpellingOutWithEvents(F, codeState, pl.LineComment, lcState, FSM.NoFsmEvent, CommentStartEvent);
                FSM.AddTransitionWithEvent(lcState, '\n', codeState, LineCommentEndEvent);
            }
            if (Str.Len(pl.MultilineCommentOpen) > 0)
            {
                var mlcState = FSM.NewState(F, Str.Literal("multi-line-comment"));
                FSM.AddTransitionSpellingOutWithEvents(F, codeState, pl.MultilineCommentOpen, mlcState, FSM.NoFsmEvent, CommentStartEvent);
                if (Str.Eq(pl.LanguageName, Str.Literal("Inform 7")))
                {
                    var smlcState = FSM.NewState(F, Str.Literal("string-in-mlc"));
                    FSM.AddTransitionSpellingOut(F, mlcState, pl.StringLiteral, smlcState);
                    FSM.AddTransitionSpellingOut(F, smlcState, pl.StringLiteral, mlcState);
                }
                FSM.AddTransitionSpellingOutWithEvents(F, mlcState, pl.MultilineCommentClose, codeState, FSM.NoFsmEvent, CommentEndEvent);
            }
            if (Str.Len(pl.WholeLineComment) > 0)
            {
                var wlcState = FSM.NewState(F, Str.Literal("whole-line-comment"));
                FSM.AddTransitionSpellingOutWithEvents(F, codeState, pl.WholeLineComment, wlcState, FSM.NoFsmEvent, CommentStartEvent);
                FSM.AddTransitionWithEvent(wlcState, '\n', codeState, LineCommentEndEvent);
            }
            if (Str.Len(pl.StringLiteral) > 0)
            {
                var stringState = FSM.NewState(F, Str.Literal("string"));
                FSM.AddTransitionSpellingOut(F, codeState, pl.StringLiteral, stringState);
                FSM.AddTransitionSpellingOut(F, stringState, pl.StringLiteral, codeState);
                if (WebNotation.SupportsMetadataInStrings(ntn))
                {
                    var smlcState = FSM.NewState(F, Str.Literal("metadata-in-string"));
                    FSM.AddTransitionSpellingOutWithEvents(F, stringState,
                        WebNotation.Left(ntn, WebNotation.MetadataInStringsMarker),
                        smlcState, FSM.AgainFsmEvent, CommandStartEvent);
                    FSM.AddTransition(smlcState, '"', codeState);
                    FSM.AddTransition(smlcState, '\n', codeState);
                    FSM.AddTransitionSpellingOutWithEvents(F, smlcState,
                        WebNotation.Right(ntn, WebNotation.MetadataInStringsMarker),
                        stringState, FSM.AgainFsmEvent, CommandEndEvent);
                }
                if (Str.Len(pl.StringLiteralEscape) > 0)
                {
                    var escapeState = FSM.NewStateFrom(F, stringState);
                    FSM.AddTransitionSpellingOut(F, stringState, pl.StringLiteralEscape, escapeState);
                    FSM.AddTransition(escapeState, 0, stringState);
                }
            }
            if (Str.Len(pl.CharacterLiteral) > 0)
            {
                var charState = FSM.NewState(F, Str.Literal("character"));
                FSM.AddTransitionSpellingOut(F, codeState, pl.CharacterLiteral, charState);
                FSM.AddTransitionSpellingOut(F, charState, pl.CharacterLiteral, codeState);
                FSM.AddTransition(charState, '\n', codeState);
                if (Str.Len(pl.CharacterLiteralEscape) > 0)
                {
                    var escapeState = FSM.NewStateFrom(F, charState);
                    FSM.AddTransitionSpellingOut(F, charState, pl.CharacterLiteralEscape, escapeState);
                    FSM.AddTransition(escapeState, 0, charState);
                }
            }
        }
        if (WebNotation.SupportsNamedHolons(ntn))
        {
            var holonNameState = FSM.NewState(F, Str.Literal("holon"));
            FSM.AddTransitionSpellingOutWithEvents(F, codeState, WebNotation.Left(ntn, WebNotation.NamedHolonsMarker),
                holonNameState, FSM.NoFsmEvent, NameStartEvent);
            FSM.AddTransitionSpellingOutWithEvents(F, holonNameState, WebNotation.Right(ntn, WebNotation.NamedHolonsMarker),
                codeState, FSM.NoFsmEvent, NameEndEvent);
        }
        if (WebNotation.SupportsFileNamedHolons(ntn))
        {
            var fileHolonNameState = FSM.NewState(F, Str.Literal("file-holon"));
            FSM.AddTransitionSpellingOutWithEvents(F, codeState, WebNotation.Left(ntn, WebNotation.FileNamedHolonsMarker),
                fileHolonNameState, FSM.NoFsmEvent, FileNameStartEvent);
            FSM.AddTransitionSpellingOutWithEvents(F, fileHolonNameState, WebNotation.Right(ntn, WebNotation.FileNamedHolonsMarker),
                codeState, FSM.NoFsmEvent, FileNameEndEvent);
        }
        if (WebNotation.SupportsVerbatimMaterial(ntn))
        {
            var verbatimState = FSM.NewState(F, Str.Literal("verbatim"));
            FSM.AddTransitionSpellingOutWithEvents(F, codeState, WebNotation.Left(ntn, WebNotation.VerbatimCodeMarker),
                verbatimState, FSM.NoFsmEvent, VerbatimStartEvent);
            FSM.AddTransitionSpellingOutWithEvents(F, verbatimState, WebNotation.Right(ntn, WebNotation.VerbatimCodeMarker),
                codeState, FSM.NoFsmEvent, VerbatimEndEvent);
        }
        return sc.Machine;
    }
}
