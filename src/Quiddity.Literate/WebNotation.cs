// Ported from inweb, literate module: Chapter 2/Web Notations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>A notation in which webs are written (upstream's <c>ls_notation</c>).</summary>
public sealed class LsNotation
{
    public WclDeclaration? Declaration;
    public TextStream Name = Str.New();
    public List<TextStream> RecognisedFilenameExtensions = [];
    public bool FootnotesInCommentary;
    public bool HolonsTrimmedAbove;
    public bool HolonsTrimmedBelow;
    public TextStream?[] LeftMarker = new TextStream?[WebNotation.NoDefinedMarkers];
    public TextStream?[] RightMarker = new TextStream?[WebNotation.NoDefinedMarkers];
    public LsClassifier MainClassifier = null!;
    public LsClassifier[] ResidueClassifier = new LsClassifier[LineClassifiers.NoDefinedOutcomes];
    public LsClassifier[] OptionsClassifier = new LsClassifier[LineClassifiers.NoDefinedOutcomes];
    public FiniteStateMachine? IndexingMachine;
    public NotationRewritingMachine Preprocessor = null!;
    public NotationRewritingMachine Postprocessor = null!;
    public NotationRewritingMachine CodePreprocessor = null!;
    public NotationRewritingMachine CodePostprocessor = null!;
    public NotationRewritingMachine CommentaryPreprocessor = null!;
    public NotationRewritingMachine CommentaryPostprocessor = null!;
    public LsClassifier? CStanza;
    public NotationRewritingMachine? PStanza;
}

/// <summary>Upstream's <c>notation_rewriting_machine</c>.</summary>
public sealed class NotationRewritingMachine
{
    public FiniteStateMachine Fsm = null!;
    public FsmState BaseState = null!;
}

/// <summary>Upstream's <c>notation_rewriter</c>.</summary>
public sealed class NotationRewriter
{
    public TextStream From = Str.New();
    public TextStream To = Str.New();
}

/// <summary>Notations for writing webs (upstream's <c>WebNotation::</c>).</summary>
public sealed class WebNotation(LiterateModule lit)
{
    public const int NamedHolonsMarker = 0;
    public const int FileNamedHolonsMarker = 1;
    public const int VerbatimCodeMarker = 2;
    public const int MetadataInStringsMarker = 3;
    public const int ParagraphTagsMarker = 4;
    public const int NoDefinedMarkers = 5;

    /// <summary>Upstream's <c>INWEB_REWRITE_FSMEVENT</c>.</summary>
    public const int InwebRewriteEvent = 2;

    private FoundationModule F => lit.Foundation;

    private LsNotation? defaultEmbeddedNotation;
    private LsNotation? defaultLsNotation;
    private int namelessNotations;

    public LsNotation New(TextStream? name)
    {
        var ntn = new LsNotation { Name = Str.Duplicate(name), MainClassifier = LineClassifiers.New() };
        for (var i = 0; i < LineClassifiers.NoDefinedOutcomes; i++)
        {
            ntn.ResidueClassifier[i] = LineClassifiers.New();
            ntn.OptionsClassifier[i] = LineClassifiers.New();
        }
        ntn.Preprocessor = NewMachine();
        ntn.Postprocessor = NewMachine();
        ntn.CodePreprocessor = NewMachine();
        ntn.CodePostprocessor = NewMachine();
        ntn.CommentaryPreprocessor = NewMachine();
        ntn.CommentaryPostprocessor = NewMachine();
        return ntn;
    }

    public LsNotation? NotationByName(LsWeb? w, TextStream? name)
    {
        if (Str.Eq(name, Str.Literal("2"))) name = Str.Literal("InwebClassic");
        var x = lit.Wcl.ResolveResource(w?.Declaration, Wcl.NotationType, name);
        return x?.ObjectDeclared as LsNotation;
    }

    public LsNotation Default(bool embedded)
    {
        if (embedded)
        {
            if (defaultEmbeddedNotation is null)
            {
                var d = lit.Wcl.ResolveResource(null, Wcl.NotationType, Str.Literal("MarkdownCode"));
                if (d is not null) defaultEmbeddedNotation = d.ObjectDeclared as LsNotation;
                if (defaultEmbeddedNotation is null)
                    F.Errors.Fatal("Unable to locate notation 'MarkdownCode' for literate programs");
            }
            return defaultEmbeddedNotation!;
        }
        if (defaultLsNotation is null)
        {
            var d = lit.Wcl.ResolveResource(null, Wcl.NotationType, Str.Literal("InwebClassic"));
            if (d is not null) defaultLsNotation = d.ObjectDeclared as LsNotation;
            if (defaultLsNotation is null)
                F.Errors.Fatal("Unable to locate notation 'InwebClassic' for literate programs");
        }
        return defaultLsNotation!;
    }

    public LsNotation? GuessFromFilename(LsWeb? w, Filename f)
    {
        var extension = Str.New();
        var penultimateExtension = Str.New();
        Filenames.WriteFinalExtension(extension, f);
        Filenames.WritePenultimateExtension(penultimateExtension, f);
        foreach (var d in lit.Wcl.ListResources(w?.Declaration, Wcl.NotationType, null))
        {
            var t = (LsNotation)d.ObjectDeclared!;
            foreach (var ext in t.RecognisedFilenameExtensions)
            {
                if (Str.BeginsWith(ext, Str.Literal(".*.")))
                {
                    if ((Str.Len(penultimateExtension) > 0) && Str.EndsWith(ext, extension)) return t;
                }
                else if (Str.EqInsensitive(ext, extension))
                {
                    return t;
                }
            }
        }
        return null;
    }

    public static void AdoptForWeb(LsWeb w, LsNotation? ntn)
    {
        if (w.WebNotation != ntn)
        {
            w.WebNotation = ntn;
            if (ntn is not null) Bibliographic.SetDatum(w, Str.Literal("Notation"), ntn.Name);
        }
    }

    public static TextStream? Left(LsNotation ntn, int feature)
    {
        if ((feature < 0) || (feature >= NoDefinedMarkers)) throw new InternalErrorException("feature out of range");
        return ntn.LeftMarker[feature];
    }

    public static TextStream? Right(LsNotation ntn, int feature)
    {
        if ((feature < 0) || (feature >= NoDefinedMarkers)) throw new InternalErrorException("feature out of range");
        return ntn.RightMarker[feature];
    }

    public static bool HasNonemptyMarkers(LsNotation ntn, int feature) =>
        (Str.Len(ntn.LeftMarker[feature]) > 0) && (Str.Len(ntn.RightMarker[feature]) > 0);

    public static bool SupportsNamedHolons(LsNotation ntn) => HasNonemptyMarkers(ntn, NamedHolonsMarker);

    public static bool SupportsVerbatimMaterial(LsNotation ntn) => HasNonemptyMarkers(ntn, VerbatimCodeMarker);

    public static bool SupportsFileNamedHolons(LsNotation ntn) => HasNonemptyMarkers(ntn, FileNamedHolonsMarker);

    public static bool SupportsMetadataInStrings(LsNotation ntn) => HasNonemptyMarkers(ntn, MetadataInStringsMarker);

    public static bool SupportsParagraphTags(LsNotation ntn) => HasNonemptyMarkers(ntn, ParagraphTagsMarker);

    public LsNotation ParseDeclaration(WclDeclaration d)
    {
        var ntn = New(Str.Literal("_pending_naming_only"));
        ntn.Declaration = d;
        var tfp = d.BodyPosition.Clone();
        foreach (var l in d.DeclarationLines)
        {
            var line = Str.New();
            Str.Copy(line, l);
            ReadDefinitionLine(line, tfp, ntn);
            tfp.LineCount++;
        }
        if ((ntn.CStanza is not null) || (ntn.PStanza is not null))
            Wcl.Error(ntn.Declaration, tfp, "notation ended without 'end'");
        d.ObjectDeclared = ntn;
        if (Str.Eq(ntn.Name, Str.Literal("_pending_naming_only")))
        {
            ntn.Name = Str.Duplicate(d.Name);
            if (Str.Len(ntn.Name) == 0)
            {
                namelessNotations++;
                Str.Clear(ntn.Name);
                F.WriteTo(ntn.Name, "NamelessNotation");
                if (namelessNotations > 1) F.WriteTo(ntn.Name, "%d", namelessNotations);
            }
        }
        else if (Wcl.CheckName(d, ntn.Name) == false)
        {
            var msg = Str.New();
            F.WriteTo(msg, "language has two different names, '%S' and '%S'", d.Name, ntn.Name);
            Wcl.Error(d, d.DeclarationPosition, msg);
        }
        return ntn;
    }

    private void ReadDefinitionLine(TextStream line, TextFilePosition tfp, LsNotation ntn)
    {
        Str.TrimWhiteSpace(line);
        var error = ApplyDefinitionLine(ntn, line);
        if (Str.Len(error) > 0) Wcl.Error(ntn.Declaration!, tfp, error);
    }

    public TextStream? ApplyDefinitionLine(LsNotation ntn, TextStream? cmd)
    {
        TextStream? error = null;
        var mr = new MatchResults();
        if (Str.IsWhitespace(cmd)) return error;
        if ((ntn.CStanza is not null) || (ntn.PStanza is not null))
        {
            if (Regexp.Match(mr, cmd, "end"))
            {
                ntn.CStanza = null;
                ntn.PStanza = null;
                return error;
            }
            if (ntn.CStanza is not null)
            {
                if (Regexp.Match(mr, cmd, "(%c*?) ==> (%c*)"))
                {
                    error = LineClassifiers.ParseRule(lit, ntn.CStanza, mr.Exp[0], mr.Exp[1]);
                }
                else if (Regexp.Match(mr, cmd, " *==> (%c*)"))
                {
                    error = LineClassifiers.ParseRule(lit, ntn.CStanza, null, mr.Exp[0]);
                }
                else
                {
                    error = Str.New();
                    F.WriteTo(error, "not a grammar line: '%S'", cmd);
                }
                return error;
            }
            if (ntn.PStanza is not null)
            {
                if (Regexp.Match(mr, cmd, "(%c*?) ==> (%c*)"))
                {
                    error = AddRewrite(ntn, ntn.PStanza, mr.Exp[0], mr.Exp[1]);
                }
                else
                {
                    error = Str.New();
                    F.WriteTo(error, "not a process line: '%S'", cmd);
                }
                return error;
            }
        }
        else
        {
            if (Regexp.Match(mr, cmd, "preprocess")) { ntn.PStanza = ntn.Preprocessor; return error; }
            if (Regexp.Match(mr, cmd, "postprocess")) { ntn.PStanza = ntn.Postprocessor; return error; }
            if (Regexp.Match(mr, cmd, "process code")) { ntn.PStanza = ntn.CodePreprocessor; return error; }
            if (Regexp.Match(mr, cmd, "postprocess code")) { ntn.PStanza = ntn.CodePostprocessor; return error; }
            if (Regexp.Match(mr, cmd, "process commentary")) { ntn.PStanza = ntn.CommentaryPreprocessor; return error; }
            if (Regexp.Match(mr, cmd, "postprocess commentary")) { ntn.PStanza = ntn.CommentaryPostprocessor; return error; }

            if (Regexp.Match(mr, cmd, "classify")) { ntn.CStanza = ntn.MainClassifier; return error; }
            if (Regexp.Match(mr, cmd, "residue of (%C+)"))
            {
                var r = LineClassifiers.OutcomeByName(mr.Exp[0]);
                if (r == LineClassifiers.NoOutcome)
                {
                    error = Str.New();
                    F.WriteTo(error, "unknown outcome '%S'", mr.Exp[0]);
                }
                else
                {
                    ntn.CStanza = ntn.ResidueClassifier[r];
                }
                return error;
            }
            if (Regexp.Match(mr, cmd, "options of (%C+)"))
            {
                var r = LineClassifiers.OutcomeByName(mr.Exp[0]);
                if (r == LineClassifiers.NoOutcome)
                {
                    error = Str.New();
                    F.WriteTo(error, "unknown outcome '%S'", mr.Exp[0]);
                }
                else
                {
                    ntn.CStanza = ntn.OptionsClassifier[r];
                }
                return error;
            }

            if (Regexp.Match(mr, cmd, "name \"(%C+)\""))
            {
                ntn.Name = Str.Duplicate(mr.Exp[0]);
                return error;
            }
            if (Regexp.Match(mr, cmd, "recognise (.%C+)"))
            {
                ntn.RecognisedFilenameExtensions.Add(Str.Duplicate(mr.Exp[0]));
                return error;
            }
            if (Regexp.Match(mr, cmd, "end"))
            {
                error = Str.Literal("unexpected 'end'");
                return error;
            }
        }
        error = Str.New();
        F.WriteTo(error, "unknown inweb notation command '%S'", cmd);
        return error;
    }

    public void ResolveDeclaration(WclDeclaration d) => lit.Conventions.SetLevel(d, Conventions.NotationLevel);

    public NotationRewritingMachine NewMachine()
    {
        var nrm = new NotationRewritingMachine { BaseState = FSM.NewState(F, Str.Literal("base")) };
        nrm.Fsm = FSM.NewMachine(nrm.BaseState);
        return nrm;
    }

    public TextStream? AddRewrite(LsNotation ntn, NotationRewritingMachine? nrm, TextStream? from, TextStream? to)
    {
        if (nrm is null) throw new InternalErrorException("no fsm");
        TextStream? error = null;
        var nr = new NotationRewriter { From = Str.Duplicate(from), To = Str.New() };
        for (var i = 0; i < Str.Len(to); i++)
        {
            if (Str.IncludesAt(to, i, Str.Literal("<SPACE>")))
            {
                Streams.PutC(' ', nr.To);
                i += 6;
            }
            else if (Str.IncludesAt(to, i, Str.Literal("<NOTHING>")))
            {
                i += 8;
            }
            else if (Str.IncludesAt(to, i, Str.Literal("<TAB>")))
            {
                Streams.PutC('\t', nr.To);
                i += 5;
            }
            else if (Str.IncludesAt(to, i, Str.Literal("<LEFTANGLE>")))
            {
                Streams.PutC('<', nr.To);
                i += 11;
            }
            else if (Str.IncludesAt(to, i, Str.Literal("<RIGHTANGLE>")))
            {
                Streams.PutC('>', nr.To);
                i += 12;
            }
            else
            {
                Streams.PutC(Str.GetAt(to, i), nr.To);
            }
        }
        FSM.AddTransitionSpellingOutWithEventsAndParameter(F, nrm.BaseState, from, nrm.BaseState,
            FSM.NoFsmEvent, InwebRewriteEvent, nr);
        return error;
    }

    public void Rewrite(TextStream? output, TextStream? text, NotationRewritingMachine nrm)
    {
        FSM.ResetMachine(nrm.Fsm);
        for (var i = 0; i < Str.Len(text); i++)
        {
            var c = Str.GetAt(text, i);
            Streams.PutC(c, output);
            var ev = FSM.CycleMachine(nrm.Fsm, c);
            if (ev == InwebRewriteEvent)
            {
                var nr = (NotationRewriter)FSM.GetLastParameter(nrm.Fsm)!;
                var backspace = Str.Len(nr.From);
                Str.Truncate(output, Str.Len(output) - backspace);
                F.WriteTo(output, "%S", nr.To);
            }
        }
    }

    public void Postprocess(TextStream? text, LsNotation ntn)
    {
        if (Str.Len(text) == 0) return;
        var processed = Str.New();
        Rewrite(processed, text, ntn.Postprocessor);
        if (Str.Ne(processed, text))
        {
            Str.Clear(text);
            Str.Copy(text, processed);
        }
    }
}
