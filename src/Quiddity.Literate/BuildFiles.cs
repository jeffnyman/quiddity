// Ported from inweb, literate module: Chapter 6/Build Files.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>The contents of a build file (upstream's <c>build_file_data</c>).</summary>
public sealed class BuildFileData
{
    public TextStream PrereleaseText = Str.New();
    public TextStream BuildCode = Str.New();
    public TextStream BuildDate = Str.New();
}

/// <summary>Build files, which record build numbers and dates (upstream's <c>BuildFiles::</c>).</summary>
public sealed class BuildFiles(LiterateModule lit)
{
    private FoundationModule F => lit.Foundation;

    public Filename? BuildFileForWeb(LsWeb ws, bool creating)
    {
        var p = ws.PathToWeb;
        if (ws.PathToWeb is not null) p = ws.PathToWeb;
        else if (ws.SingleFile is not null) p = Filenames.Up(ws.SingleFile);
        else if (ws.Declaration!.AssociatedPath is not null) p = ws.Declaration.AssociatedPath;
        else if (ws.Declaration.AssociatedFile is not null) p = Filenames.Up(ws.Declaration.AssociatedFile);
        var f = Filenames.In(p, Str.Literal("build.txt"));
        if (TextFiles.Exists(F, f)) return f;
        if (creating) { New(f); return f; }
        return null;
    }

    public static BuildFileData NewData() => new();

    public BuildFileData Read(Filename f)
    {
        var bfd = NewData();
        TextFiles.Read(F, f, false, "unable to read build file", true, BuildFileHelper, null, bfd);
        return bfd;
    }

    private void BuildFileHelper(TextStream text, TextFilePosition tfp, BuildFileData bfd)
    {
        if (Str.Len(text) == 0) return;
        var mr = new MatchResults();
        if (Regexp.Match(mr, text, "Build Date: *(%c*)"))
            bfd.BuildDate = Str.Duplicate(mr.Exp[0]);
        else if (Regexp.Match(mr, text, "Build Number: *(%c*)"))
            bfd.BuildCode = Str.Duplicate(mr.Exp[0]);
        else if (Regexp.Match(mr, text, "Prerelease: *(%c*)"))
            bfd.PrereleaseText = Str.Duplicate(mr.Exp[0]);
        else
            F.Errors.InTextFile("can't parse build file line", tfp);
    }

    public void Write(BuildFileData bfd, Filename f)
    {
        var output = Streams.OpenToFile(F, f, TextEncoding.Utf8);
        if (output is null)
        {
            F.Errors.FatalWithFile("can't write build file", f);
            return;
        }
        if (Str.Len(bfd.PrereleaseText) > 0)
            F.WriteTo(output, "Prerelease: %S\n", bfd.PrereleaseText);
        F.WriteTo(output, "Build Date: %S\n", bfd.BuildDate);
        if (Str.Len(bfd.BuildCode) > 0)
            F.WriteTo(output, "Build Number: %S\n", bfd.BuildCode);
        Streams.Close(output);
    }

    public void New(Filename f)
    {
        var bfd = NewData();
        Today(bfd.BuildDate);
        F.WriteTo(bfd.BuildCode, "1A01");
        Write(bfd, f);
    }

    public void SetBibliographicDataFor(LsWeb ws)
    {
        var f = BuildFileForWeb(ws, false);
        if (f is not null)
        {
            var bfd = Read(f);
            if (Str.Len(bfd.PrereleaseText) > 0)
                Bibliographic.SetDatum(ws, Str.Literal("Prerelease"), bfd.PrereleaseText);
            if (Str.Len(bfd.BuildCode) > 0)
                Bibliographic.SetDatum(ws, Str.Literal("Build Number"), bfd.BuildCode);
            if (Str.Len(bfd.BuildDate) > 0)
                Bibliographic.SetDatum(ws, Str.Literal("Build Date"), bfd.BuildDate);
        }
    }

    public void DeduceSemver(LsWeb ws)
    {
        var preset = true;
        var combined = Str.New();
        var s = Bibliographic.GetDatum(ws, Str.Literal("Semantic Version Number"));
        if (Str.Len(s) > 0)
        {
            preset = false;
            F.WriteTo(combined, "%S", s);
        }
        else
        {
            var v = Bibliographic.GetDatum(ws, Str.Literal("Version Number"));
            if (Str.Len(v) > 0) F.WriteTo(combined, "%S", v);
            var p = Bibliographic.GetDatum(ws, Str.Literal("Prerelease"));
            if (Str.Len(p) > 0) F.WriteTo(combined, "-%S", p);
            var b = Bibliographic.GetDatum(ws, Str.Literal("Build Number"));
            if (Str.Len(b) > 0) F.WriteTo(combined, "+%S", b);
            if (Bibliographic.DatumHasBeenSet(ws, Str.Literal("Version Number"))) preset = false;
            if (Bibliographic.DatumHasBeenSet(ws, Str.Literal("Prerelease"))) preset = false;
            if (Bibliographic.DatumHasBeenSet(ws, Str.Literal("Build Number"))) preset = false;
        }
        if (Str.Len(combined) > 0)
        {
            ws.VersionNumber = VersionNumbers.FromText(combined);
            if (VersionNumbers.IsNull(ws.VersionNumber))
            {
                F.Errors.FatalWithText("Combined version '%S' does not comply with the semver standard", combined);
            }
            else
            {
                if (preset) Bibliographic.PresetDatum(ws, Str.Literal("Semantic Version Number"), combined);
                else Bibliographic.SetDatum(ws, Str.Literal("Semantic Version Number"), combined);
            }
        }
    }

    private static readonly string[] MonthName =
        ["January", "February", "March", "April", "May", "June",
         "July", "August", "September", "October", "November", "December"];

    public void Today(TextStream? output)
    {
        var present = F.Time.Present;
        F.WriteTo(output, "%d %s %d", present.Day, MonthName[present.Month - 1], present.Year);
    }
}
