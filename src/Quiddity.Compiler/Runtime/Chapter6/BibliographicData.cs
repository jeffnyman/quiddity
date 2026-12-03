// Ported from Inform 7, runtime module: Chapter 6/Bibliographic Data.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public sealed partial class RuntimeModule
{
    public int EncodeConstantTextBibliographically; // encode_constant_text_bibliographically
}

public static partial class RTBibliographicData
{
    public static int InBibliographicMode(CompilerModule cm) => cm.Runtime.EncodeConstantTextBibliographically;

    public static void CompileConstants(CompilerModule cm)
    {
        var ifm = cm.If;
        cm.Runtime.EncodeConstantTextBibliographically = 1;
        if (ifm.StoryTitleVar is not null)
        {
            // Compile the I6 Story constant
            var iname = Hierarchy.Find(cm, RuntimeModule.StoryHl);
            if (VariableSubjects.HasInitialValueSet(cm, ifm.StoryTitleVar) != 0)
            {
                NonlocalVariables.InitialValueAsPlainText(cm, ifm.StoryTitleVar);
                Emit.InitialValueAsConstant(cm, iname, ifm.StoryTitleVar);
                Emit.InitialValueAsRawText(cm, Hierarchy.Find(cm, RuntimeModule.StoryMdHl),
                    ifm.StoryTitleVar);
            }
            else
            {
                Emit.TextConstantFromWideString(cm, iname, WideText.FromString("\"Welcome\""));
                Emit.TextConstant(cm, Hierarchy.Find(cm, RuntimeModule.StoryMdHl), Str.Literal("Untitled"));
            }
            Hierarchy.MakeAvailable(cm, iname);
        }
        if (ifm.StoryHeadlineVar is not null)
        {
            // Compile the I6 Headline constant
            var iname = Hierarchy.Find(cm, RuntimeModule.HeadlineHl);
            if (VariableSubjects.HasInitialValueSet(cm, ifm.StoryHeadlineVar) != 0)
            {
                NonlocalVariables.InitialValueAsPlainText(cm, ifm.StoryHeadlineVar);
                Emit.InitialValueAsConstant(cm, iname, ifm.StoryHeadlineVar);
                Emit.InitialValueAsRawText(cm, Hierarchy.Find(cm, RuntimeModule.HeadlineMdHl),
                    ifm.StoryHeadlineVar);
            }
            else
            {
                Emit.TextConstantFromWideString(cm, iname, WideText.FromString("\"An Interactive Fiction\""));
                Emit.TextConstant(cm, Hierarchy.Find(cm, RuntimeModule.HeadlineMdHl),
                    Str.Literal("An Interactive Fiction"));
            }
            Hierarchy.MakeAvailable(cm, iname);
        }
        if (ifm.StoryAuthorVar is not null)
        {
            // Compile the I6 Story Author constant
            if (VariableSubjects.HasInitialValueSet(cm, ifm.StoryAuthorVar) != 0)
            {
                var iname = Hierarchy.Find(cm, RuntimeModule.StoryAuthorHl);
                NonlocalVariables.InitialValueAsPlainText(cm, ifm.StoryAuthorVar);
                Emit.InitialValueAsConstant(cm, iname, ifm.StoryAuthorVar);
                Hierarchy.MakeAvailable(cm, iname);
                Emit.InitialValueAsRawText(cm, Hierarchy.Find(cm, RuntimeModule.AuthorMdHl),
                    ifm.StoryAuthorVar);
            }
            else
            {
                var iname = Hierarchy.Find(cm, RuntimeModule.StoryAuthorHl);
                Emit.UncheckedNumericConstant(cm, iname, 0);
                Hierarchy.MakeAvailable(cm, iname);
                Emit.TextConstant(cm, Hierarchy.Find(cm, RuntimeModule.AuthorMdHl), Str.Literal("Anonymous"));
            }
        }
        if (ifm.StoryReleaseNumberVar is not null)
        {
            // Compile the I6 Release directive
            if (VariableSubjects.HasInitialValueSet(cm, ifm.StoryReleaseNumberVar) != 0)
            {
                var iname = Hierarchy.Find(cm, RuntimeModule.ReleaseHl);
                Emit.InitialValueAsConstant(cm, iname, ifm.StoryReleaseNumberVar);
                Hierarchy.MakeAvailable(cm, iname);
            }
            Emit.InitialValueAsConstant(cm, Hierarchy.Find(cm, RuntimeModule.ReleaseMdHl),
                ifm.StoryReleaseNumberVar);
            var V = Projects.GetVersion(Task.Project(cm));
            if (!VersionNumbers.IsNull(V))
            {
                var iname = Hierarchy.Find(cm, RuntimeModule.StoryVersionMdHl);
                var v = Str.New();
                cm.Foundation.WriteTo(v, "%v", V);
                Emit.TextConstant(cm, iname, v);
            }
        }
        if (ifm.StorySerialNumberVar is not null)
        {
            // Compile the I6 serial number, based on the date
            var iname = Hierarchy.Find(cm, RuntimeModule.SerialHl);
            Emit.InitialValueAsRawText(cm, iname, ifm.StorySerialNumberVar);
            Hierarchy.MakeAvailable(cm, iname);
            Emit.InitialValueAsRawText(cm, Hierarchy.Find(cm, RuntimeModule.SerialMdHl),
                ifm.StorySerialNumberVar);
        }
        else
        {
            // Compile a serial number given explicitly
            var iname = Hierarchy.Find(cm, RuntimeModule.SerialHl);
            var SN = Str.New();
            WriteSerialCode(cm, SN);
            Emit.TextConstant(cm, Hierarchy.Find(cm, RuntimeModule.SerialMdHl), SN);
            Emit.SerialNumber(cm, iname, SN);
            Hierarchy.MakeAvailable(cm, iname);
        }
        {
            // Compile some other metadata
            Emit.TextConstant(cm, Hierarchy.Find(cm, RuntimeModule.IfidMdHl), BibliographicData.ReadUuid(cm));
            var lang = Str.New();
            var L = Projects.GetLanguageOfPlay(Task.Project(cm));
            if (L is null) cm.Foundation.WriteTo(lang, "English");
            else cm.Foundation.WriteTo(lang, "%S", L.AsCopy.Edition.Work.Title);
            Emit.TextConstant(cm, Hierarchy.Find(cm, RuntimeModule.LanguageMdHl), lang);
            var E = BibliographicData.EpisodeNumber(cm);
            if (E >= 0)
            {
                Emit.NumericConstant(cm, Hierarchy.Find(cm, RuntimeModule.EpisodeNumberMdHl), (uint)E);
                var series = Str.New();
                cm.Foundation.WriteTo(series, "%w", BibliographicData.SeriesName(cm));
                Emit.TextConstant(cm, Hierarchy.Find(cm, RuntimeModule.SeriesNameMdHl), series);
            }
            if (VariableSubjects.HasInitialValueSet(cm, ifm.StoryDescriptionVar) != 0)
                Emit.InitialValueAsRawText(cm, Hierarchy.Find(cm, RuntimeModule.DescriptionMdHl),
                    ifm.StoryDescriptionVar);
            else
                Emit.TextConstant(cm, Hierarchy.Find(cm, RuntimeModule.DescriptionMdHl), Str.Literal("None"));
            if (VariableSubjects.HasInitialValueSet(cm, ifm.StoryGenreVar) != 0)
                Emit.InitialValueAsRawText(cm, Hierarchy.Find(cm, RuntimeModule.GenreMdHl),
                    ifm.StoryGenreVar);
            else
                Emit.TextConstant(cm, Hierarchy.Find(cm, RuntimeModule.GenreMdHl), Str.Literal("Fiction"));
            if (VariableSubjects.HasInitialValueSet(cm, ifm.StoryCreationYearVar) != 0)
                Emit.InitialValueAsRawText(cm, Hierarchy.Find(cm, RuntimeModule.YearMdHl),
                    ifm.StoryCreationYearVar);
            else
                Emit.TextConstant(cm, Hierarchy.Find(cm, RuntimeModule.YearMdHl), Str.Literal("(This year)"));
            Emit.InitialValueAsRawText(cm, Hierarchy.Find(cm, RuntimeModule.LicenceMdHl), ifm.StoryLicenceVar);
            Emit.InitialValueAsRawText(cm, Hierarchy.Find(cm, RuntimeModule.CopyrightMdHl), ifm.StoryCopyrightVar);
            Emit.InitialValueAsRawText(cm, Hierarchy.Find(cm, RuntimeModule.OriginUrlMdHl), ifm.StoryOriginUrlVar);
            Emit.InitialValueAsRawText(cm, Hierarchy.Find(cm, RuntimeModule.RightsHistoryMdHl), ifm.StoryRightsHistoryVar);
        }
        cm.Runtime.EncodeConstantTextBibliographically = 0;
    }

    public static void WriteSerialCode(CompilerModule cm, TextStream? OUT)
    {
        var present = cm.Foundation.Time.Present;
        // upstream's tm_year counts from 1900, so this is the year modulo 100
        var yearDigits = (present.Year - 1900) % 100;
        cm.Foundation.WriteTo(OUT, "%02d%02d%02d",
            yearDigits, present.Month, present.Day);
    }

    public static void IFIDText(CompilerModule cm)
    {
        var uuid = BibliographicData.ReadUuid(cm);
        var UUIDArrayIname = Hierarchy.Find(cm, RuntimeModule.UuidArrayHl);
        Emit.TextConstant(cm, UUIDArrayIname, uuid);
        Hierarchy.MakeAvailable(cm, UUIDArrayIname);
    }

    public static InterName? IFIDIname(CompilerModule cm) => Hierarchy.Find(cm, RuntimeModule.UuidArrayHl);

    public static int StoryAuthorGiven(CompilerModule cm)
    {
        if (cm.If.StoryAuthorVar is not null &&
            VariableSubjects.HasInitialValueSet(cm, cm.If.StoryAuthorVar) != 0)
            return 1;
        return 0;
    }
}
