// Ported from inweb, literate module: Chapter 1/Web Contents Pages.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>Reading the contents page of a web (upstream's <c>WebContents::</c>).</summary>
public sealed class WebContents(LiterateModule lit)
{
    /// <summary>Upstream's <c>web_contents_state</c>.</summary>
    private sealed class State
    {
        public required LsWeb W;
        public int RelativeLineCount;
        public bool InBiblio;
        public int InPurpose;
        public LsChapter? ChapterBeingScanned;
        public TextStream ChapterDirName = Str.New();
        public TextStream TitlingLineToInsert = Str.New();
        public TextStream At = Str.New();
        public Pathname? PathTo;
        public LsModule ReadingFrom = null!;
        public bool SyntaxExternallySet;
        public bool IncludingModules;
        public bool MainWebNotModule;
        public int SectionCount;
        public LsSection? LastSection;
        public bool AllowKvps;
        public bool ExtensionForm;

        /// <summary>Upstream's <c>purpose_mode</c>: <c>FALSE</c>, <c>TRUE</c> or <c>NOT_APPLICABLE</c>.</summary>
        public int PurposeMode;

        public TextStream? Purpose;
    }

    private const int NotApplicable = -1;

    private FoundationModule F => lit.Foundation;

    public void ReadContentsPage(LsWeb w, LsModule ofModule, bool includingModules, Pathname? path)
    {
        var d = w.Declaration!;
        if (ofModule != w.MainModule)
        {
            var f = WebModules.ContentsFilename(ofModule);
            var d2 = lit.Wcl.ReadForTypeOnly(f, Wcl.WebType);
            if (Wcl.CountErrors(d2) > 0) return;
            d = d2!;
            if (d.DeclarationType != Wcl.WebType)
            {
                var tfp0 = TextFiles.At(f, 1);
                Wcl.Error(d, tfp0, "this seems not to be a contents page despite its name");
            }
            if (Wcl.CountErrors(d) > 0) { lit.Wcl.ReportErrors(d); return; }
        }
        var rs = new State
        {
            W = w,
            RelativeLineCount = 1,
            ReadingFrom = ofModule,
            InBiblio = true,
            InPurpose = 0,
            ChapterBeingScanned = null,
            IncludingModules = includingModules,
            PathTo = path,
            SyntaxExternallySet = false,
            MainWebNotModule = path is null,
            SectionCount = 0,
            LastSection = null,
            AllowKvps = true,
            ExtensionForm = false,
            PurposeMode = 0,
            Purpose = null,
        };
        if (w.WebNotation is null)
            WebNotation.AdoptForWeb(w, lit.WebNotation.Default(false));
        else
            rs.SyntaxExternallySet = true;

        var tfp = d.BodyPosition.Clone();
        foreach (var l in d.DeclarationLines.ToList())
        {
            var line = Str.New();
            Str.Copy(line, l);
            ReadContentsLine(line, tfp, rs);
            tfp.LineCount++;
            rs.RelativeLineCount++;
        }
        if (Wcl.CountErrors(d) > 0) lit.Wcl.ReportErrors(d);
    }

    private void ReadContentsLine(TextStream line, TextFilePosition tfp, State rs)
    {
        if (rs.RelativeLineCount == 1)
        {
            var mr = new MatchResults();
            if (Regexp.Match(mr, line, "Version (%C+) of the (%c+) by (%c+).* *") ||
                Regexp.Match(mr, line, "Version (%C+) of (%c+) by (%c+).* *"))
            {
                Bibliographic.SetDatum(rs.W, Str.Literal("Version"), mr.Exp[0]);
                Bibliographic.SetDatum(rs.W, Str.Literal("Title"), mr.Exp[1]);
                Bibliographic.SetDatum(rs.W, Str.Literal("Author"), mr.Exp[2]);
                rs.ExtensionForm = true;
                return;
            }
            if (Regexp.Match(mr, line, "The (%c+) by (%c+).* *") ||
                Regexp.Match(mr, line, "(%c+) by (%c+).* *"))
            {
                Bibliographic.SetDatum(rs.W, Str.Literal("Title"), mr.Exp[0]);
                Bibliographic.SetDatum(rs.W, Str.Literal("Author"), mr.Exp[1]);
                rs.ExtensionForm = true;
                return;
            }
        }
        else if (rs.ExtensionForm)
        {
            var mr = new MatchResults();
            if ((rs.PurposeMode == 0) && Regexp.Match(mr, line, " *\"(%c*)"))
            {
                rs.PurposeMode = 1;
                rs.Purpose = Str.New();
            }
            if (rs.PurposeMode == 1)
            {
                if (Str.Len(rs.Purpose) > 0) F.WriteTo(rs.Purpose, " ");
                F.WriteTo(rs.Purpose, "%S", line);
                Str.TrimWhiteSpace(rs.Purpose);
                if (Str.GetLastChar(rs.Purpose) == '"')
                {
                    rs.PurposeMode = NotApplicable;
                    Str.DeleteFirstCharacter(rs.Purpose);
                    Str.DeleteLastCharacter(rs.Purpose);
                    Bibliographic.SetDatum(rs.W, Str.Literal("Purpose"), rs.Purpose);
                }
                return;
            }
        }

        {
            var mr = new MatchResults();
            if (rs.AllowKvps && Regexp.Match(mr, line, "Notation: (%c+) *"))
            {
                var ntn = lit.WebNotation.NotationByName(rs.W, mr.Exp[0]);
                if (ntn is not null) WebNotation.AdoptForWeb(rs.W, ntn);
            }
            if (rs.AllowKvps && Regexp.Match(mr, line, "Web Syntax Version: (%c+) *"))
            {
                Wcl.Error(rs.W.Declaration!, tfp, "'Web Syntax Version' has been withdrawn");
                var ntn = lit.WebNotation.NotationByName(rs.W, mr.Exp[0]);
                if (ntn is not null) WebNotation.AdoptForWeb(rs.W, ntn);
            }
        }

        var beginsWithWhiteSpace = Characters.IsWhitespace(Str.GetFirstChar(line));
        Str.TrimWhiteSpace(line);

        {
            var mr = new MatchResults();
            if (rs.InBiblio && Regexp.Match(mr, line, "at: *\"(%c+)\" *"))
            {
                rs.At = Str.Duplicate(mr.Exp[0]);
                return;
            }
            if (rs.InBiblio)
            {
                if ((rs.AllowKvps == false) ||
                    (lit.Bibliographic.ParseKvp(rs.W, line, rs.MainWebNotModule, tfp, null, true) == false))
                    rs.InBiblio = false;
            }
            if ((rs.InBiblio == false) && (Str.IsWhitespace(line) == false))
            {
                if (beginsWithWhiteSpace == false)
                {
                    if (Str.GetFirstChar(line) == '"')
                    {
                        rs.InPurpose = 1;
                        Str.DeleteFirstCharacter(line);
                    }
                    if (rs.InPurpose == 1)
                    {
                        if ((Str.Len(line) > 0) && (Str.GetLastChar(line) == '"'))
                        {
                            Str.Truncate(line, Str.Len(line) - 1);
                            rs.InPurpose = 0;
                        }
                        if (rs.ChapterBeingScanned is not null)
                        {
                            var r = rs.ChapterBeingScanned.Rubric;
                            if (Str.Len(r) > 0) F.WriteTo(r, " ");
                            F.WriteTo(r, "%S", line);
                        }
                    }
                    else
                    {
                        NewChapter(line, tfp, rs);
                    }
                }
                else
                {
                    NewSection(line, tfp, rs);
                }
            }
        }
    }

    private void NewChapter(TextStream line, TextFilePosition tfp, State rs)
    {
        var newChapterRange = Str.New();
        var pdfLeafname = Str.New();
        TextStream? languageName = null;

        var mr = new MatchResults();
        if (Regexp.Match(mr, line, "(%c*%C) %(Independent(%c*)%)"))
        {
            var titleAlone = mr.Exp[0];
            languageName = mr.Exp[1];
            var mr2 = new MatchResults();
            if (Regexp.Match(mr2, languageName, " *"))
            {
                languageName = Bibliographic.GetDatum(rs.W, Str.Literal("Language"));
            }
            else if (Regexp.Match(mr2, languageName, " *(%c*?) *"))
            {
                // Upstream keeps a pointer to this capture and then disposes of the match
                // results, closing the stream, so what follows reads freed memory and is
                // undefined: a gcc build of the oracle reads it as empty text, a clang build
                // halts with "stream_copy from file stream". Quiddity treats it as empty, so a
                // language named for an independent chapter is in effect ignored.
                languageName = mr2.Exp[0];
                Str.Clear(languageName);
            }
            Str.Copy(line, titleAlone);
        }
        var thisIsAChapter = true;
        Str.Clear(rs.ChapterDirName);
        if (Str.EqWideString(line, "Sections"))
        {
            F.WriteTo(newChapterRange, "S");
            F.WriteTo(rs.ChapterDirName, "Sections");
            F.WriteTo(pdfLeafname, "Sections.pdf");
            rs.W.Chaptered = false;
            Str.Clear(rs.TitlingLineToInsert);
        }
        else if (Str.EqWideString(line, "Preliminaries"))
        {
            F.WriteTo(newChapterRange, "P");
            F.WriteTo(rs.ChapterDirName, "Preliminaries");
            Str.Clear(rs.TitlingLineToInsert);
            F.WriteTo(rs.TitlingLineToInsert, "%S.", line);
            F.WriteTo(pdfLeafname, "Preliminaries.pdf");
            rs.W.Chaptered = true;
        }
        else if (Str.EqWideString(line, "Manual"))
        {
            F.WriteTo(newChapterRange, "M");
            F.WriteTo(rs.ChapterDirName, "Manual");
            Str.Clear(rs.TitlingLineToInsert);
            F.WriteTo(rs.TitlingLineToInsert, "%S.", line);
            F.WriteTo(pdfLeafname, "Manual.pdf");
            rs.W.Chaptered = true;
        }
        else if (Regexp.Match(mr, line, "Header: (%c+)"))
        {
            var p = rs.PathTo ?? rs.W.PathToWeb;
            p = Pathnames.Down(p, Str.Literal("Headers"));
            var hf = Filenames.In(p, mr.Exp[0]);
            rs.W.HeaderFilenames.Add(hf);
            thisIsAChapter = false;
        }
        else if (Regexp.Match(mr, line, "Import: (%c+)"))
        {
            var imported = lit.WebModules.Find(rs.W, mr.Exp[0]);
            if (imported is null)
            {
                var err = Str.New();
                F.WriteTo(err, "unable to find module '%S'", mr.Exp[0]);
                F.Errors.InTextFileS(err, tfp);
            }
            else if (rs.IncludingModules)
            {
                var saveNtn = rs.W.WebNotation;
                ReadContentsPage(rs.W, imported, rs.IncludingModules, imported.ModuleLocation);
                WebNotation.AdoptForWeb(rs.W, saveNtn);
            }
            thisIsAChapter = false;
        }
        else if (Regexp.Match(mr, line, "Chapter (%d+): %c+"))
        {
            var n = Str.Atoi(mr.Exp[0], 0);
            F.WriteTo(newChapterRange, "%d", n);
            F.WriteTo(rs.ChapterDirName, "Chapter %d", n);
            Str.Clear(rs.TitlingLineToInsert);
            F.WriteTo(rs.TitlingLineToInsert, "%S.", line);
            F.WriteTo(pdfLeafname, "Chapter-%d.pdf", n);
            rs.W.Chaptered = true;
        }
        else if (Regexp.Match(mr, line, "Appendix (%c): %c+"))
        {
            var letter = mr.Exp[0];
            Str.Copy(newChapterRange, letter);
            F.WriteTo(rs.ChapterDirName, "Appendix %S", letter);
            Str.Clear(rs.TitlingLineToInsert);
            F.WriteTo(rs.TitlingLineToInsert, "%S.", line);
            F.WriteTo(pdfLeafname, "Appendix-%S.pdf", letter);
            rs.W.Chaptered = true;
        }
        else
        {
            var err = Str.New();
            F.WriteTo(err, "segment not understood: %S", line);
            F.Errors.InTextFileS(err, tfp);
            F.WriteTo(F.StdErr, "(Must be 'Chapter <number>: Title', 'Appendix <letter A to O>: Title',\n");
            F.WriteTo(F.StdErr, "'Manual', 'Preliminaries' or 'Sections')\n");
        }

        if (thisIsAChapter)
        {
            var c = WebStructure.NewLsChapter(rs.W, newChapterRange, line);
            if (rs.MainWebNotModule == false) c.Imported = true;
            c.ChLanguageName = languageName;
            WebModules.AddChapter(rs.ReadingFrom, c);
            rs.ChapterBeingScanned = c;
        }
    }

    private void NewSection(TextStream line, TextFilePosition tfp, State rs)
    {
        var s = lit.WebStructure.NewLsSection(rs.ChapterBeingScanned, line, rs.At);
        s.TitlingLineToInsert = Str.Duplicate(rs.TitlingLineToInsert);
        Str.Clear(rs.TitlingLineToInsert);
        rs.SectionCount++;
        rs.LastSection = s;

        s.SectLanguageName = rs.ChapterBeingScanned!.ChLanguageName;
        var mr = new MatchResults();
        if (Regexp.Match(mr, line, "(%c*%C) %(Independent (%c*) *%)"))
        {
            var titleAlone = mr.Exp[0];
            var p = mr.Exp[1];
            if (Str.Len(p) == 0) p = Bibliographic.GetDatum(rs.W, Str.Literal("Language"));
            s.IsIndependentTarget = true;
            s.SectLanguageName = Str.Duplicate(p);
            Str.Copy(s.SectTitle, titleAlone);
        }

        if (s.SourceFileForSection is null)
        {
            var leafnameToUse = Str.New();
            var p = rs.PathTo ?? rs.W.PathToWeb;
            if (Str.Len(s.SectClaimedLocation) > 0)
                F.WriteTo(leafnameToUse, "%S", s.SectClaimedLocation);
            else
                F.WriteTo(leafnameToUse, "%S", s.SectTitle);
            Filename? f = Filenames.FromTextRelative(p, leafnameToUse);

            if (Str.Len(s.SectClaimedLocation) == 0)
            {
                Str.Clear(s.SectTitle);
                Filenames.WriteUnextendedLeafname(s.SectTitle, f);
            }

            if (TextFiles.Exists(F, f) == false)
            {
                var unextended = Str.New();
                Filenames.WriteUnextendedLeafname(unextended, f);
                f = FindFile(F, Filenames.Up(f), unextended);
                if ((f is null) && (Str.Len(rs.ChapterDirName) > 0))
                    f = FindFile(F, Pathnames.Down(p, rs.ChapterDirName), unextended);
            }
            s.SourceFileForSection = f;
            if (f is null)
            {
                var err = Str.New();
                F.WriteTo(err, "unable to locate the section '%S'", leafnameToUse);
                F.Errors.InTextFileS(err, tfp);
            }
        }
    }

    public static Filename? FindFile(FoundationModule foundation, Pathname? p, TextStream? unextended)
    {
        var leaf = Str.New();
        Str.Concatenate(leaf, unextended);
        Str.Concatenate(leaf, Str.Literal(".w"));
        Filename? f = Filenames.In(p, leaf);
        if (TextFiles.Exists(foundation, f) == false)
        {
            Str.Clear(leaf);
            Str.Concatenate(leaf, unextended);
            Str.Concatenate(leaf, Str.Literal(".i6t"));
            f = Filenames.In(p, leaf);
            if (TextFiles.Exists(foundation, f) == false)
            {
                Str.Clear(leaf);
                Str.Concatenate(leaf, unextended);
                Str.Concatenate(leaf, Str.Literal(".md"));
                f = Filenames.In(p, leaf);
                if (TextFiles.Exists(foundation, f) == false) f = null;
            }
        }
        return f;
    }
}
