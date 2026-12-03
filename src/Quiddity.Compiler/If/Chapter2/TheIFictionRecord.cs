// Ported from Inform 7, if module: Chapter 2/The iFiction Record.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public static partial class IFiction
{
    public static void WriteIfictionRecord(CompilerModule cm, TextStream? OUT, ReleaseInstructions? rel)
    {
        var f = cm.Foundation;
        var m = cm.If;
        var present = f.Time.Present;
        f.WriteTo(OUT, "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n");
        f.WriteTo(OUT, "<ifindex version=\"1.0\" " +
            "xmlns=\"http://babel.ifarchive.org/protocol/iFiction/\">\n"); Streams.Indent(OUT);
        f.WriteTo(OUT, "<story>\n"); Streams.Indent(OUT);
        var header = rel!.ExistingStoryHeader;
        int H(int i) => header[i];
        var storyFormat = TargetVMs.GetIFictionFormat(Task.Vm(cm));

        f.WriteTo(OUT, "<identification>\n"); Streams.Indent(OUT);
        f.WriteTo(OUT, "<ifid>%S</ifid>\n", BibliographicData.ReadUuid(cm));
        if (Task.WrapsExistingStoryfile(cm) != 0)
        {
            f.WriteTo(OUT, "<ifid>ZCODE-%d-%c%c%c%c%c%c",
                H(2) * 256 + H(3),
                H(0x12), H(0x13), H(0x14),
                H(0x15), H(0x16), H(0x17));
            if ((H(0x12) != '8') || Characters.IsDigit((uint)H(0x12)))
                f.WriteTo(OUT, "-%04x", H(0x1c) * 256 + H(0x1d));
            f.WriteTo(OUT, "</ifid>\n");
        }
        f.WriteTo(OUT, "<format>%S</format>\n", storyFormat);
        Streams.Outdent(OUT); f.WriteTo(OUT, "</identification>\n");

        f.WriteTo(OUT, "<bibliographic>\n"); Streams.Indent(OUT);
        f.WriteTo(OUT, "<title>");
        if (WriteVarToXML(cm, OUT, m.StoryTitleVar) == 0) f.WriteTo(OUT, "Untitled");
        f.WriteTo(OUT, "</title>\n");
        f.WriteTo(OUT, "<author>");
        if (WriteVarToXML(cm, OUT, m.StoryAuthorVar) == 0) f.WriteTo(OUT, "Anonymous");
        f.WriteTo(OUT, "</author>\n");
        f.WriteTo(OUT, "<headline>");
        if (WriteVarToXML(cm, OUT, m.StoryHeadlineVar) == 0)
            f.WriteTo(OUT, "An Interactive Fiction");
        f.WriteTo(OUT, "</headline>\n");
        f.WriteTo(OUT, "<genre>");
        if (WriteVarToXML(cm, OUT, m.StoryGenreVar) == 0) f.WriteTo(OUT, "Fiction");
        f.WriteTo(OUT, "</genre>\n");
        f.WriteTo(OUT, "<firstpublished>");
        if (WriteVarToXML(cm, OUT, m.StoryCreationYearVar) == 0)
            f.WriteTo(OUT, "%d", present.Year);
        f.WriteTo(OUT, "</firstpublished>\n");
        if (VariableSubjects.HasInitialValueSet(cm, m.StoryDescriptionVar) != 0)
        {
            f.WriteTo(OUT, "<description>");
            WriteVarToXML(cm, OUT, m.StoryDescriptionVar);
            f.WriteTo(OUT, "</description>\n");
        }
        f.WriteTo(OUT, "<language>");
        Quiddity.Supervisor.Languages.WriteIsoCode(cm.Supervisor, OUT, Projects.GetLanguageOfPlay(Task.Project(cm)));
        f.WriteTo(OUT, "</language>\n");
        f.WriteTo(OUT, "<group>Inform</group>\n");
        if (m.EpisodeNumber >= 0)
        {
            f.WriteTo(OUT, "<seriesnumber>%d</seriesnumber>\n", m.EpisodeNumber);
            f.WriteTo(OUT, "<series>%w</series>\n", m.SeriesName);
        }
        Streams.Outdent(OUT); f.WriteTo(OUT, "</bibliographic>\n");

        if (f.Memory.NumberCreated<AuxiliaryFile>() > 0)
        {
            f.WriteTo(OUT, "<resources>\n"); Streams.Indent(OUT);
            foreach (var af in f.Memory.LoopOver<AuxiliaryFile>())
            {
                f.WriteTo(OUT, "<auxiliary>\n"); Streams.Indent(OUT);
                f.WriteTo(OUT, "<leafname>");
                var relt = Str.New();
                Filenames.ToTextRelative(relt, af.NameOfOriginalFile,
                    Projects.MaterialsPath(Task.Project(cm)));
                f.Html.WriteXmlSafeText(OUT, relt);
                f.WriteTo(OUT, "</leafname>\n");
                if (Str.Len(af.BriefDescription) > 0)
                {
                    f.WriteTo(OUT, "<description>");
                    f.Html.WriteXmlSafeText(OUT, af.BriefDescription);
                    f.WriteTo(OUT, "</description>\n");
                }
                Streams.Outdent(OUT); f.WriteTo(OUT, "</auxiliary>\n");
            }
            Streams.Outdent(OUT); f.WriteTo(OUT, "</resources>\n");
        }
        if (rel.ReleaseCover != 0)
        {
            f.WriteTo(OUT, "<cover>\n"); Streams.Indent(OUT);
            f.WriteTo(OUT, "<format>%s</format>\n", rel.CoverArtFormat);
            f.WriteTo(OUT, "<height>%d</height>\n", (int)rel.Height);
            f.WriteTo(OUT, "<width>%d</width>\n", (int)rel.Width);
            if (rel.CoverAltText >= 0)
            {
                cm.Words.Word.Dequote(rel.CoverAltText);
                f.WriteTo(OUT, "<description>%N</description>\n", rel.CoverAltText);
            }
            else
            {
                f.WriteTo(OUT, "<description>%w</description>\n", Figures.DescriptionOfCoverArt(cm));
            }
            Streams.Outdent(OUT); f.WriteTo(OUT, "</cover>\n");
        }

        f.WriteTo(OUT, "<releases>\n"); Streams.Indent(OUT);
        f.WriteTo(OUT, "<attached>\n"); Streams.Indent(OUT);
        f.WriteTo(OUT, "<release>\n"); Streams.Indent(OUT);
        if (Task.WrapsExistingStoryfile(cm) != 0)
        {
            f.WriteTo(OUT, "<releasedate>%s%c%c-%c%c-%c%c</releasedate>\n",
                (Characters.IsDigit((uint)H(0x12)) &&
                    (H(0x12) != '8') && (H(0x12) != '9')) ? "20" : "19",
                H(0x12), H(0x13), H(0x14),
                H(0x15), H(0x16), H(0x17));
            f.WriteTo(OUT, "<version>%d</version>\n", H(2) * 256 + H(3));
            if (Characters.IsDigit((uint)H(0x3c)) &&
                (Characters.IsDigit((uint)H(0x3d)) || (H(0x3d) == '.')) &&
                Characters.IsDigit((uint)H(0x3e)) && Characters.IsDigit((uint)H(0x3f)))
            {
                if (H(0x3d) == '.')
                {
                    f.WriteTo(OUT, "<compiler>Inform 6</compiler>\n");
                    f.WriteTo(OUT, "<compilerversion>%c%c%c%c</compilerversion>\n",
                        H(0x3c), H(0x3d), H(0x3e), H(0x3f));
                }
                else
                {
                    f.WriteTo(OUT, "<compiler>Inform 1-5</compiler>\n");
                    f.WriteTo(OUT, "<compilerversion>%c%c%c%c</compilerversion>\n",
                        H(0x3c), H(0x3d), H(0x3e), H(0x3f));
                }
            }
            else
            {
                f.WriteTo(OUT, "<compiler>ZILCH</compiler>\n");
                f.WriteTo(OUT, "<compilerversion>%d</compilerversion>\n", H(0x00));
            }
        }
        else
        {
            f.WriteTo(OUT, "<releasedate>%04d-%02d-%02d</releasedate>\n",
                present.Year, present.Month, present.Day);
            if ((m.StoryReleaseNumberVar is not null) &&
                (VariableSubjects.HasInitialValueSet(cm, m.StoryReleaseNumberVar) != 0))
            {
                f.WriteTo(OUT, "<version>");
                WriteVarToXML(cm, OUT, m.StoryReleaseNumberVar);
                f.WriteTo(OUT, "</version>\n");
            }
            else f.WriteTo(OUT, "<version>1</version>\n");
            f.WriteTo(OUT, "<compiler>Inform 7</compiler>\n");
            f.WriteTo(OUT, "<compilerversion>%B (build %B)</compilerversion>\n", 0, 1);
        }
        Streams.Outdent(OUT); f.WriteTo(OUT, "</release>\n");
        Streams.Outdent(OUT); f.WriteTo(OUT, "</attached>\n");
        Streams.Outdent(OUT); f.WriteTo(OUT, "</releases>\n");

        f.WriteTo(OUT, "<colophon>\n"); Streams.Indent(OUT);
        f.WriteTo(OUT, "<generator>Inform 7</generator>\n");
        f.WriteTo(OUT, "<generatorversion>%B (build %B)</generatorversion>\n", 0, 1);
        f.WriteTo(OUT, "<originated>20%02d-%02d-%02d</originated>\n",
            present.Year - 2000, present.Month, present.Day);
        Streams.Outdent(OUT); f.WriteTo(OUT, "</colophon>\n");

        f.WriteTo(OUT, "<%S>\n", storyFormat); Streams.Indent(OUT);
        if (Task.WrapsExistingStoryfile(cm) != 0)
        {
            f.WriteTo(OUT, "<serial>%c%c%c%c%c%c</serial>\n",
                H(0x12), H(0x13), H(0x14),
                H(0x15), H(0x16), H(0x17));
            f.WriteTo(OUT, "<release>%d</release>\n", H(2) * 256 + H(3));
            f.WriteTo(OUT, "<checksum>%04x</checksum>\n", H(0x1c) * 256 + H(0x1d));
            if (Characters.IsDigit((uint)H(0x3c)) &&
                (Characters.IsDigit((uint)H(0x3d)) || (H(0x3d) == '.')) &&
                Characters.IsDigit((uint)H(0x3e)) && Characters.IsDigit((uint)H(0x3f)))
            {
                f.WriteTo(OUT, "<compiler>Inform v%c%c%c%c</compiler>\n",
                    H(0x3c), H(0x3d), H(0x3e), H(0x3f));
            }
            else
            {
                f.WriteTo(OUT, "<compiler>Infocom ZIL</compiler>\n");
            }
        }
        else
        {
            f.WriteTo(OUT, "<serial>%02d%02d%02d</serial>\n",
                present.Year - 2000, present.Month, present.Day);
            if ((m.StoryReleaseNumberVar is not null) &&
                (VariableSubjects.HasInitialValueSet(cm, m.StoryReleaseNumberVar) != 0))
            {
                f.WriteTo(OUT, "<release>");
                WriteVarToXML(cm, OUT, m.StoryReleaseNumberVar);
                f.WriteTo(OUT, "</release>\n");
            }
            else f.WriteTo(OUT, "<release>1</release>\n");
            f.WriteTo(OUT, "<compiler>Inform %B (build %B)</compiler>\n", 0, 1);
        }
        if (rel.ReleaseCover != 0)
            f.WriteTo(OUT, "<coverpicture>1</coverpicture>\n");
        Streams.Outdent(OUT); f.WriteTo(OUT, "</%S>\n", storyFormat);

        Streams.Outdent(OUT); f.WriteTo(OUT, "</story>\n");
        Streams.Outdent(OUT); f.WriteTo(OUT, "</ifindex>\n");
    }

    public static int WriteVarToXML(CompilerModule cm, TextStream? OUT, NonlocalVariable? nlv)
    {
        NonlocalVariables.InitialValueAsPlainText(cm, nlv);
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
                    BibliographicData.CompileBibliographicText(cm, OUT, cm.Words.Lexer.WordText(w1), IFModule.XmlBibtextMode);
                }
            }
            return 1;
        }
        return 0;
    }
}
