// Ported from inweb, literate module: Chapter 1/Single-File Webs.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>Webs held in a single file (upstream's <c>SingleFileWebs::</c>).</summary>
public sealed class SingleFileWebs(LiterateModule lit)
{
    /// <summary>Upstream's <c>sfw_reader_state</c>.</summary>
    private sealed class State
    {
        public required LsWeb W;
        public LsNotation? DetectedSyntax;
        public ProgrammingLanguage? DetectedLanguage;
        public int SkipFrom;
        public int SkipTo;
        public bool ReadingOpeningStanza;
        public int LineCount;
    }

    public void Reconnoiter(LsWeb w)
    {
        var rs = new State
        {
            W = w,
            DetectedSyntax = w.WebNotation,
            DetectedLanguage = null,
            SkipFrom = 0,
            SkipTo = 0,
            LineCount = 0,
            ReadingOpeningStanza = true,
        };
        if (w.WebNotation is not null) WebNotation.AdoptForWeb(w, w.WebNotation);

        var d = w.Declaration!;
        var tfp = d.BodyPosition.Clone();
        foreach (var l in d.DeclarationLines.ToList())
        {
            var line = Str.New();
            Str.Copy(line, l);
            ReadSfLine(line, tfp, rs);
            tfp.LineCount++;
        }
        if (Wcl.CountErrors(d) > 0) { lit.Wcl.ReportErrors(d); return; }

        var c = WebStructure.NewLsChapter(w, Str.Literal("S"), Str.Literal("Sections"));
        WebModules.AddChapter(w.MainModule, c);
        var s = lit.WebStructure.NewLsSection(c, Str.Literal("All"), null);
        s.SourceFileForSection = w.SingleFile;
        s.SourceDeclarationForSection = d;
        if (rs.SkipFrom > 0) s.SkipFrom = rs.SkipFrom;
        if (rs.SkipTo > 0) s.SkipTo = rs.SkipTo;

        if (rs.DetectedSyntax is null)
        {
            if (w.SingleFile is not null)
                rs.DetectedSyntax = lit.WebNotation.GuessFromFilename(w, w.SingleFile);
            rs.DetectedSyntax ??= lit.WebNotation.Default(w.Declaration!.Scope is not null);
        }
        if (rs.DetectedLanguage is null)
        {
            if (w.SingleFile is not null)
                rs.DetectedLanguage = lit.Languages.GuessFromFilename(w, w.SingleFile, 2);
        }

        WebNotation.AdoptForWeb(w, rs.DetectedSyntax);
        if (rs.DetectedLanguage is not null) WebStructure.SetLanguage(w, rs.DetectedLanguage);
    }

    private void ReadSfLine(TextStream line, TextFilePosition tfp, State rs)
    {
        var f = lit.Foundation;
        rs.LineCount++;
        if (Str.IsWhitespace(line)) rs.ReadingOpeningStanza = false;
        if (rs.ReadingOpeningStanza)
        {
            var mr = new MatchResults();
            if (Regexp.Match(mr, line, "Import: (%c+)"))
            {
                var imported = lit.WebModules.Find(rs.W, mr.Exp[0]);
                if (imported is null)
                {
                    var err = Str.New();
                    f.WriteTo(err, "unable to find module '%S'", mr.Exp[0]);
                    f.Errors.InTextFileS(err, tfp);
                }
                else
                {
                    var saveNtn = rs.W.WebNotation;
                    lit.WebContents.ReadContentsPage(rs.W, imported, true, imported.ModuleLocation);
                    rs.W.IsPage = false;
                    WebNotation.AdoptForWeb(rs.W, saveNtn);
                }
                rs.SkipFrom = 1;
                rs.SkipTo = tfp.LineCount;
            }
            else
            {
                var key = Str.New();
                if ((Conventions.GetInt(rs.W, Conventions.SingleFileMetadataPairs) != 0) &&
                    lit.Bibliographic.ParseKvp(rs.W, line, true, tfp, key, false))
                {
                    if (Str.Eq(key, Str.Literal("Web Syntax Version")))
                    {
                        Wcl.Error(rs.W.Declaration!, tfp, "'Web Syntax Version' has been withdrawn");
                        var ntn = lit.WebNotation.NotationByName(rs.W, Bibliographic.GetDatum(rs.W, key));
                        if (ntn is not null) rs.DetectedSyntax = ntn;
                    }
                    if (Str.Eq(key, Str.Literal("Notation")))
                    {
                        var ntn = lit.WebNotation.NotationByName(rs.W, Bibliographic.GetDatum(rs.W, key));
                        if (ntn is not null) rs.DetectedSyntax = ntn;
                    }
                    if (Str.Eq(key, Str.Literal("Language")))
                    {
                        var pl = lit.Languages.Find(rs.W, Bibliographic.GetDatum(rs.W, key));
                        if (pl is not null) rs.DetectedLanguage = pl;
                    }
                    rs.SkipFrom = 1;
                    rs.SkipTo = tfp.LineCount;
                }
                else
                {
                    rs.ReadingOpeningStanza = false;
                }
            }
        }
    }
}
