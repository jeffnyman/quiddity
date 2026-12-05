// Ported from Inform 7, if module: Chapter 2/The Blurb File.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public const int BibliographicTextTruncation = 31; // BIBLIOGRAPHIC_TEXT_TRUNCATION
}

public static partial class BlurbFile
{
    public static void Write(CompilerModule cm, TextStream? OUT, ReleaseInstructions? rel)
    {
        var f = cm.Foundation;
        var m = cm.If;
        var ires = cm.Html.InstalledFiles;
        var TEMP = Str.New();
        {
            if ((m.StoryTitleVar is not null) &&
                (VariableSubjects.HasInitialValueSet(cm, m.StoryTitleVar) != 0))
            {
                WriteVarToText(cm, TEMP, m.StoryTitleVar, IFModule.TruncateBibtextMode);
                for (var i = 0; i < Str.Len(TEMP); i++)
                {
                    var c = Str.GetAt(TEMP, i);
                    if ((c == ':') || (c == '/') || (c == '\\') || (c == '.') ||
                        (c == '*') || (c == '#'))
                        Str.PutAt(TEMP, i, '-');
                }
            }
            else
            {
                f.WriteTo(TEMP, "story");
            }
            f.WriteTo(TEMP, ".%S", TargetVMs.GetBlorbedExtension(Task.Vm(cm)));
        }
        f.WriteTo(OUT, "! Blurb file created by Inform %B (build %B)\n\n", 0, 1);
        f.WriteTo(OUT, "status \"%f\" \"%f\"\n",
            ires.Filename(InstalledFiles.CblorbReportModelIres),
            Task.CblorbReportFile(cm));
        f.WriteTo(OUT, "\n! Identification\n\n");
        f.WriteTo(OUT, "project folder \"%p\"\n", Projects.Path(Task.Project(cm)));
        f.WriteTo(OUT, "release to \"%p\"\n", Task.ReleasePath(cm));
        f.WriteTo(OUT, "\n! Blorb instructions\n\n");
        {
            f.WriteTo(OUT, "storyfile leafname \""); Streams.Copy(OUT, TEMP); f.WriteTo(OUT, "\"\n");
            var F = StoryfileOriginal(cm);
            if (F is not null) f.WriteTo(OUT, "storyfile \"%f\" include\n", F);
            f.WriteTo(OUT, "ifiction \"%f\" include\n", Task.IfictionRecordFile(cm));
        }
        if (rel!.ReleaseCover != 0)
        {
            Filename? large;
            if (rel.CoverArtFormat == "jpg")
                large = Task.LargeCoverArtFile(cm, 1);
            else
                large = Task.LargeCoverArtFile(cm, 0);
            f.WriteTo(OUT, "cover \"%f\"\n", large);
            Figures.WriteCoverBlurbCommand(cm, OUT, large, rel.CoverAltText);
        }
        else
        {
            f.WriteTo(OUT, "cover \"%f\"\n",
                ires.Filename(InstalledFiles.LargeDefaultCoverArtIres));
            Figures.WriteCoverBlurbCommand(cm, OUT,
                ires.Filename(InstalledFiles.LargeDefaultCoverArtIres), -1);
            if (rel.ReleaseWebsite != 0)
            {
                f.WriteTo(OUT, "release file \"%f\"\n",
                    ires.Filename(InstalledFiles.LargeDefaultCoverArtIres));
                f.WriteTo(OUT, "release file \"%f\"\n",
                    ires.Filename(InstalledFiles.SmallDefaultCoverArtIres));
            }
        }
        Figures.WriteBlurbCommands(cm, OUT);
        Sounds.WriteBlurbCommands(cm, OUT);
        InternalFiles.WriteBlurbCommands(cm, OUT);
        f.WriteTo(OUT, "\n! Placeholder variables\n\n");
        {
            f.WriteTo(OUT, "placeholder [IFID] = \"%S\"\n", BibliographicData.ReadUuid(cm));

            if (VariableSubjects.HasInitialValueSet(cm, m.StoryReleaseNumberVar) != 0)
            {
                f.WriteTo(OUT, "placeholder [RELEASE] = \"");
                WriteVarToText(cm, OUT, m.StoryReleaseNumberVar, IFModule.XmlBibtextMode);
                f.WriteTo(OUT, "\"\n");
            }
            else f.WriteTo(OUT, "placeholder [RELEASE] = \"1\"\n");

            if (VariableSubjects.HasInitialValueSet(cm, m.StoryCreationYearVar) != 0)
            {
                f.WriteTo(OUT, "placeholder [YEAR] = \"");
                WriteVarToText(cm, OUT, m.StoryCreationYearVar, IFModule.XmlBibtextMode);
                f.WriteTo(OUT, "\"\n");
            }
            else f.WriteTo(OUT, "placeholder [YEAR] = \"%d\"\n", f.Time.Present.Year);

            if (VariableSubjects.HasInitialValueSet(cm, m.StoryTitleVar) != 0)
            {
                NonlocalVariables.InitialValueAsPlainText(cm, m.StoryTitleVar);
                f.WriteTo(OUT, "placeholder [TITLE] = \"");
                WriteVarToText(cm, OUT, m.StoryTitleVar, IFModule.XmlBibtextMode);
                f.WriteTo(OUT, "\"\n");
            }
            else f.WriteTo(OUT, "placeholder [TITLE] = \"Untitled\"\n");

            if (VariableSubjects.HasInitialValueSet(cm, m.StoryAuthorVar) != 0)
            {
                NonlocalVariables.InitialValueAsPlainText(cm, m.StoryAuthorVar);
                f.WriteTo(OUT, "placeholder [AUTHOR] = \"");
                WriteVarToText(cm, OUT, m.StoryAuthorVar, IFModule.XmlBibtextMode);
                f.WriteTo(OUT, "\"\n");
            }
            else f.WriteTo(OUT, "placeholder [AUTHOR] = \"Anonymous\"\n");

            if (VariableSubjects.HasInitialValueSet(cm, m.StoryDescriptionVar) != 0)
            {
                NonlocalVariables.InitialValueAsPlainText(cm, m.StoryDescriptionVar);
                f.WriteTo(OUT, "placeholder [BLURB] = \"");
                WriteVarToText(cm, OUT, m.StoryDescriptionVar, IFModule.XmlBibtextMode);
                f.WriteTo(OUT, "\"\n");
            }
            else f.WriteTo(OUT, "placeholder [BLURB] = \"A work of interactive fiction.\"\n");
        }
        f.WriteTo(OUT, "\n! Other material to release\n\n");
        {
            if (rel.ReleaseSource != 0)
            {
                if (rel.SourcePublic != 0) f.WriteTo(OUT, "source public\n"); else f.WriteTo(OUT, "source\n");
            }
            if (rel.ReleaseSolution != 0)
            {
                if (rel.SolutionPublic != 0) f.WriteTo(OUT, "solution public\n"); else f.WriteTo(OUT, "solution\n");
            }
            if (rel.ReleaseCard != 0)
            {
                if (rel.CardPublic != 0) f.WriteTo(OUT, "ifiction public\n"); else f.WriteTo(OUT, "ifiction\n");
            }
        }
        {
            foreach (var af in f.Memory.LoopOver<AuxiliaryFile>())
            {
                var relt = Str.New();
                Pathnames.ToTextRelative(relt, af.FolderToReleaseTo, Task.ReleasePath(cm));
                f.WriteTo(OUT, "auxiliary \"%f\" \"%S\" \"%S\"\n",
                    af.NameOfOriginalFile,
                    (Str.Len(af.BriefDescription) > 0) ? af.BriefDescription : Str.Literal("--"),
                    (Str.Len(relt) > 0) ? relt : Str.Literal("--"));
            }
            if (rel.ReleaseBooklet != 0)
            {
                f.WriteTo(OUT, "auxiliary \"%f\" \"Introduction to IF\" \"--\"\n",
                    ires.Filename(InstalledFiles.IntroBookletIres));
            }
            if (rel.ReleasePostcard != 0)
            {
                f.WriteTo(OUT, "auxiliary \"%f\" \"IF Postcard\" \"--\"\n",
                    ires.Filename(InstalledFiles.IntroPostcardIres));
                f.WriteTo(OUT, "placeholder [OTHERCREDITS] = \"The postcard was written by Andrew Plotkin " +
                    "and designed by Lea Albaugh.\"\n");
            }
            if (LicenceDeclaration.AnythingToDeclare(cm) != 0)
            {
                f.WriteTo(OUT, "auxiliary \"%f\" \"%S\" \"--\"\n",
                    Task.LicensesFile(cm, rel.ReleaseWebsite),
                    Str.Literal("Copyright"));
            }
        }
        var templatesDeclared = false;
        if (rel.ReleaseInterpreter != 0)
        {
            f.WriteTo(OUT, "\n! Interpreter instructions\n\n");
            f.WriteTo(OUT, "placeholder [ENCODEDSTORYFILE] = \"");
            Streams.Copy(OUT, TEMP);
            f.WriteTo(OUT, ".js\"\n");
            DeclareTemplatePaths(cm, OUT, ref templatesDeclared);

            if (Str.Len(rel.InterpreterTemplateLeafname) == 0)
                rel.InterpreterTemplateLeafname = TargetVMs.GetDefaultInterpreter(Task.Vm(cm));
            var ext = TargetVMs.GetBlorbedExtension(Task.Vm(cm));
            f.WriteTo(OUT, "placeholder [INTERPRETERSCRIPTS] = \" ");
            foreach (var af in f.Memory.LoopOver<AuxiliaryFile>())
                if (af.FromPayload == IFModule.JavascriptPayload)
                {
                    var relt = Str.New();
                    Filenames.ToTextRelative(relt, af.NameOfOriginalFile,
                        Projects.MaterialsPath(Task.Project(cm)));
                    f.WriteTo(OUT, "<script src='%S'></script>", relt);
                }
            foreach (var af in f.Memory.LoopOver<AuxiliaryFile>())
                if (af.FromPayload == IFModule.CssPayload)
                {
                    var relt = Str.New();
                    Filenames.ToTextRelative(relt, af.NameOfOriginalFile,
                        Projects.MaterialsPath(Task.Project(cm)));
                    f.WriteTo(OUT, "<link rel='stylesheet' href='%S' type='text/css' media='all'></link>", relt);
                }
            f.WriteTo(OUT, "\"\n");
            f.WriteTo(OUT, "interpreter \"%S\" \"%c\"\n", rel.InterpreterTemplateLeafname,
                (int)Str.GetFirstChar(ext));

            var SF =
                (rel.SeparatedResources != 0) ?
                StoryfileOriginal(cm) :
                Filenames.In(Task.ReleasePath(cm), TEMP);
            if (SF is not null)
            {
                f.WriteTo(OUT, "base64 \"%f\" to \"%p%c", SF, Task.ReleasedInterpreterPath(cm),
                    (int)'/');
            }
            Streams.Copy(OUT, TEMP);
            f.WriteTo(OUT, ".js\"\n");

            if (rel.SeparatedResources != 0)
                f.WriteTo(OUT, "js resource map to \"%p%cjsresourcemap.js\"\n", Task.ReleasedInterpreterPath(cm),
                    (int)'/');
        }
        if (rel.SeparatedResources != 0)
        {
            f.WriteTo(OUT, "copy pictures to \"%p%c\"\n", Task.ReleasedFiguresPath(cm), (int)'/');
            f.WriteTo(OUT, "copy sounds to \"%p%c\"\n", Task.ReleasedSoundsPath(cm), (int)'/');
            var leaf = Str.New();
            f.WriteTo(leaf, "%S.resourcemap.json", TEMP);
            var F = Filenames.In(Task.ReleasePath(cm), leaf);
            f.WriteTo(OUT, "resource map to \"%f\"\n", F);
        }
        if (rel.ReleaseWebsite != 0)
        {
            f.WriteTo(OUT, "\n! Website instructions\n\n");
            DeclareTemplatePaths(cm, OUT, ref templatesDeclared);
            if (Wide.Cmp(rel.WebsiteTemplateLeafname.AsSpan(), WideText.FromString("Classic").AsSpan()) != 0)
                f.WriteTo(OUT, "css\n");
            f.WriteTo(OUT, "website \"%w\"\n", rel.WebsiteTemplateLeafname);
        }
        {
            SyntaxTree.TraverseText(Task.SyntaxTree(cm)!, OUT, (o, p) => VisitToQuote(cm, o, p));
            var docs = cm.Html.DocReferences;
            if (rel.ReleaseCover == 0)
            {
                f.WriteTo(OUT, "status alternative ||Using 'Release along with cover art', to " +
                    "provide something more distinctive than the default artwork above");
                docs.LinkTo(OUT, Str.Literal("release_cover"), 0);
                f.WriteTo(OUT, "||\n");
            }
            if (rel.ReleaseWebsite == 0)
            {
                f.WriteTo(OUT, "status alternative ||Using 'Release along with a website'");
                docs.LinkTo(OUT, Str.Literal("release_website"), 0);
                f.WriteTo(OUT, "||\n");
            }
            if (rel.ReleaseInterpreter == 0)
            {
                f.WriteTo(OUT, "status alternative ||Using 'Release along with an interpreter', " +
                    "for in-browser play on your website");
                docs.LinkTo(OUT, Str.Literal("release_interpreter"), 0);
                f.WriteTo(OUT, "||\n");
            }
            if (f.Memory.NumberCreated<AuxiliaryFile>() == 0)
            {
                f.WriteTo(OUT, "status alternative ||Using 'Release along with a file of " +
                    "\"Such-and-Such\" called \"whatever.pdf\"', perhaps to add a " +
                    "manual, or a welcoming note");
                docs.LinkTo(OUT, Str.Literal("release_files"), 0);
                f.WriteTo(OUT, "||\n");
            }

            if (rel.ReleaseSource == 0)
            {
                f.WriteTo(OUT, "status alternative ||Using 'Release along with the source text'");
                docs.LinkTo(OUT, Str.Literal("release_source"), 0);
                f.WriteTo(OUT, "||\n");
            }

            if (rel.ReleaseSolution == 0)
            {
                f.WriteTo(OUT, "status alternative ||Using 'Release along with a solution'");
                docs.LinkTo(OUT, Str.Literal("release_solution"), 0);
                f.WriteTo(OUT, "||\n");
            }

            if (rel.ReleaseCard == 0)
            {
                f.WriteTo(OUT, "status alternative ||Using 'Release along with the library card'");
                docs.LinkTo(OUT, Str.Literal("release_card"), 0);
                f.WriteTo(OUT, "||\n");
            }

            if (rel.ReleaseBooklet == 0)
            {
                f.WriteTo(OUT, "status alternative ||Using 'Release along with the introductory booklet'");
                docs.LinkTo(OUT, Str.Literal("release_booklet"), 0);
                f.WriteTo(OUT, "||\n");
            }

            if (rel.ReleasePostcard == 0)
            {
                f.WriteTo(OUT, "status alternative ||Using 'Release along with the introductory postcard'");
                docs.LinkTo(OUT, Str.Literal("release_postcard"), 0);
                f.WriteTo(OUT, "||\n");
            }
        }
    }

    /// <summary>Upstream's paragraphs "Declare where the templates are" and "Declare template path for M".</summary>
    private static void DeclareTemplatePaths(CompilerModule cm, TextStream? OUT, ref bool templatesDeclared)
    {
        if (templatesDeclared) return;
        var f = cm.Foundation;
        var L = Projects.NestList(Task.Project(cm));
        var declared = new List<TextStream>();
        void DeclareFor(InbuildNest M)
        {
            var TP = TemplateManager.PathWithinNest(M);
            if (Directories.Exists(cm.Foundation, TP))
            {
                var declaration = Str.New();
                f.WriteTo(declaration, "template path \"%p\"\n", TP);
                var already = false;
                foreach (var done in declared)
                    if (Str.Eq(done, declaration))
                        already = true;
                if (!already)
                {
                    f.WriteTo(OUT, "%S", declaration);
                    declared.Add(declaration);
                }
            }
        }
        foreach (var N in L)
        {
            DeclareFor(N);
            if (Nests.GetTag(N) == Nests.MaterialsNestTag)
            {
                foreach (var E in Task.Project(cm)!.ExtensionsIncluded)
                {
                    var P = Extensions.MaterialsPath(E);
                    if (P is not null)
                        DeclareFor(Nests.New(P));
                }
            }
        }
        templatesDeclared = true;
    }

    public static Filename? StoryfileOriginal(CompilerModule cm)
    {
        var F = Task.ExistingStoryfileFile(cm);
        if (F is null) F = Task.StoryfileFile(cm);
        return F;
    }

    public static void VisitToQuote(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        if ((Node.GetType(p) == NodeType.SentenceNt) && (p!.Down is not null))
        {
            var sm = cm.Linguistics.Annot.SpecialMeaning.Get(p.Down);
            if (SpecialMeanings.Is(sm, BootVerbs.Smf(cm, IfReleaseInstructions.ReleaseAlongWithSMF)))
            {
                var TEMP = Str.New();
                LinkTo(cm, TEMP, Wordings.FirstWn(Node.GetText(p)), true);
                cm.Foundation.WriteTo(OUT, "status instruction ||");
                Streams.Copy(OUT, TEMP);
                cm.Foundation.WriteTo(OUT, "||\n");
            }
        }
    }

    /// <summary>
    /// Upstream's <c>IndexUtilities::link_to</c>, which the index module's port gives only an
    /// index session: this is the same function without one.
    /// </summary>
    private static void LinkTo(CompilerModule cm, TextStream? OUT, int wn, bool nonbreakingSpace)
    {
        var f = cm.Foundation;
        var sl = cm.Words.Lexer.WordLocation(wn);
        var E = Extensions.CorrespondingTo(sl.FileOfOrigin);
        if (E is not null)
        {
            if (!Extensions.IsStandard(E))
            {
                f.WriteTo(OUT, nonbreakingSpace ? "&nbsp;" : " ");
                Works.BeginExtensionLink(f, OUT, E.AsCopy.Edition.Work, null);
                f.Html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/Revealext.png");
                Works.EndExtensionLink(f, OUT, E.AsCopy.Edition.Work);
            }
            return;
        }
        cm.Html.SourceLinks.Link(OUT, sl, nonbreakingSpace);
    }

    public static int WriteVarToText(CompilerModule cm, TextStream? OUT, NonlocalVariable? nlv, int mode)
    {
        if ((nlv is not null) && (VariableSubjects.HasInitialValueSet(cm, nlv) != 0))
        {
            var val = NonlocalVariables.SubstituteConstants(cm,
                VariableSubjects.GetInitialValue(cm, nlv));
            var K = NonlocalVariables.Kind(cm, nlv);
            if (Node.Is(val, NodeType.UnknownNt))
            {
                if (Quiddity.Kinds.Kinds.Eq(K, cm.Kinds.KNumber)) cm.Foundation.WriteTo(OUT, "0");
            }
            else
            {
                if (Quiddity.Kinds.Kinds.Eq(K, cm.Kinds.KNumber))
                {
                    var N = CompileValues.ConstantToPair(cm, val, K);
                    cm.Foundation.WriteTo(OUT, "%d", (int)InterValuePairs.ToNumber(N));
                }
                else
                {
                    var W = Node.GetText(val);
                    var w1 = Wordings.FirstWn(W);
                    BibliographicData.CompileBibliographicText(cm, OUT, cm.Words.Lexer.WordText(w1), mode);
                }
            }
            return 1;
        }
        return 0;
    }
}
