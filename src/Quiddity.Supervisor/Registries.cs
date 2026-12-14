// Ported from Inform 7, inbuild/supervisor-module: Chapter 2/Registries.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Html;

namespace Quiddity.Supervisor;

/// <summary>
/// A registry (upstream's <c>inbuild_registry</c>): a nest with metadata, intended to be
/// presented as an online source from which Inform resources can be downloaded.
/// </summary>
public sealed class InbuildRegistry
{
    public SupervisorModule Supervisor { get; internal set; } = null!;
    public Pathname? Location { get; internal set; }
    public InbuildNest Nest { get; internal set; } = null!;
    public JsonValue? Roster { get; internal set; }
}

public sealed partial class SupervisorModule
{
    /// <summary>Upstream's <c>JSON_registry_metadata_requirements</c>, loaded once.</summary>
    internal Dict? JsonRegistryMetadataRequirements;
}

/// <summary>Registries and the preprocessing of their pages (upstream's <c>Registries::</c>).</summary>
public static class Registries
{
    public static InbuildRegistry New(SupervisorModule s, Pathname? P) => new()
    {
        Supervisor = s,
        Location = P,
        Nest = Nests.New(Pathnames.Down(P, Str.Literal("payloads"))),
        Roster = null,
    };

    // ------------------------------------------------------------------------
    // The roster

    /// <summary>
    /// Reads <c>roster.json</c>, which must match the schema in
    /// <c>registry-metadata.jsonr</c>; returns false, after printing errors, if it does
    /// not, or does not exist.
    /// </summary>
    public static bool ReadRoster(InbuildRegistry? R)
    {
        if (R is null) InternalErrorException.Raise("no registry", "inbuild/supervisor-module/Chapter 2/Registries.w", 36);
        var s = R!.Supervisor;
        var f = s.Foundation;
        R.Roster = null;
        var F = Filenames.In(R.Location, Str.Literal("roster.json"));
        if (!TextFiles.Exists(s.Foundation, F))
        {
            f.WriteTo(f.StdErr, "%f: roster file does not exist\n", F);
            return false;
        }
        var contents = Str.New();
        TextFiles.Read(f, F, false, "unable to read file of JSON metadata", true,
            JsonMetadata.ReadMetadataFileHelper, null, contents);
        var tfp = TextFiles.At(F, 1);
        var obj = Json.Decode(contents, tfp);
        if (obj is not null && obj.JsonType == JsonType.Error)
        {
            f.WriteTo(f.StdErr, "%f: JSON syntax error: %S\n", F, obj.IfError);
            return false;
        }
        else
        {
            var req = Requirements(s);
            var validationErrors = new List<TextStream>();
            if (!Json.Validate(obj, req, validationErrors))
            {
                foreach (var err in validationErrors)
                    f.WriteTo(f.StdErr, "%f: metadata did not validate: '%S'\n", F, err);
                return false;
            }
        }
        R.Roster = obj;
        return true;
    }

    /// <summary>The schema for registry metadata, loaded the first time it is needed.</summary>
    public static JsonRequirement? Requirements(SupervisorModule s)
    {
        if (s.JsonRegistryMetadataRequirements is null)
        {
            var F = s.Html.InstalledFiles.Filename(InstalledFiles.RegistryJsonReqsIres);
            s.JsonRegistryMetadataRequirements = Json.ReadRequirementsFile(s.Foundation, null, F);
        }
        var req = Json.LookUpRequirements(s.JsonRegistryMetadataRequirements, Str.Literal("registry-metadata"));
        if (req is null) InternalErrorException.Raise("JSON metadata file did not define <registry-metadata>", "inbuild/supervisor-module/Chapter 2/Registries.w", 80);
        return req;
    }

    // ------------------------------------------------------------------------
    // Building

    /// <summary>Preprocesses each file <c>R/source/X.Y</c> into <c>R/X.Y</c>.</summary>
    public static void Build(InbuildRegistry? R)
    {
        if (R is null) InternalErrorException.Raise("no registry", "inbuild/supervisor-module/Chapter 2/Registries.w", 92);
        var f = R!.Supervisor.Foundation;
        var ML = new List<PreprocessorMacro>();

        // Construct the list of custom macros for this sort of preprocessing
        Preprocessor.NewMacro(f, ML, Str.Literal("include"), Str.Literal("file: LEAFNAME"), IncludeExpander, null);
        Preprocessor.NewMacro(f, ML, Str.Literal("include-css"), Str.Literal("?platform: PLATFORM"), CssExpander, null);
        Preprocessor.NewMacro(f, ML, Str.Literal("process"), Str.Literal("file: LEAFNAME"), ProcessExpander, null);
        Preprocessor.DoNotSuppressWhitespace(
            Preprocessor.NewMacro(f, ML, Str.Literal("section"), Str.Literal("of: ID"), SectionExpander, null));
        Preprocessor.DoNotSuppressWhitespace(
            Preprocessor.NewMacro(f, ML, Str.Literal("subsection"), Str.Literal("of: ID"), SubsectionExpander, null));
        Preprocessor.DoNotSuppressWhitespace(
            Preprocessor.NewMacro(f, ML, Str.Literal("author"), Str.Literal("of: ID ?escape: WHICH"), AuthorExpander, null));
        Preprocessor.DoNotSuppressWhitespace(
            Preprocessor.NewMacro(f, ML, Str.Literal("title"), Str.Literal("of: ID ?escape: WHICH"), TitleExpander, null));
        Preprocessor.DoNotSuppressWhitespace(
            Preprocessor.NewMacro(f, ML, Str.Literal("version"), Str.Literal("of: ID ?escape: WHICH"), VersionExpander, null));
        Preprocessor.DoNotSuppressWhitespace(
            Preprocessor.NewMacro(f, ML, Str.Literal("summary"), Str.Literal("of: ID ?escape: WHICH"), SummaryExpander, null));
        Preprocessor.DoNotSuppressWhitespace(
            Preprocessor.NewMacro(f, ML, Str.Literal("forum-thread"), Str.Literal("of: ID"), ThreadExpander, null));
        Preprocessor.DoNotSuppressWhitespace(
            Preprocessor.NewMacro(f, ML, Str.Literal("section-mark"), Str.Literal("of: ID"), SectionMarkExpander, null));
        Preprocessor.DoNotSuppressWhitespace(
            Preprocessor.NewMacro(f, ML, Str.Literal("section-title"), Str.Literal("of: ID"), SectionTitleExpander, null));
        Preprocessor.DoNotSuppressWhitespace(
            Preprocessor.NewMacro(f, ML, Str.Literal("subsection-mark"), Str.Literal("of: ID"), SubsectionMarkExpander, null));
        Preprocessor.DoNotSuppressWhitespace(
            Preprocessor.NewMacro(f, ML, Str.Literal("subsection-title"), Str.Literal("of: ID"), SubsectionTitleExpander, null));
        Preprocessor.NewLoopMacro(f, ML, Str.Literal("sections"), null, SectionsExpander, null);
        Preprocessor.NewLoopMacro(f, ML, Str.Literal("subsections"), Str.Literal("in: SECTION"), SubsectionsExpander, null);
        Preprocessor.NewLoopMacro(f, ML, Str.Literal("resources"), Str.Literal("in: SECTION"), ResourcesExpander, null);
        Preprocessor.NewLoopMacro(f, ML, Str.Literal("if-forum-thread"), Str.Literal("for: ID"), IfForumThreadExpander, null);

        var S = Pathnames.Down(R.Location, Str.Literal("source"));
        var L = Directories.Listing(R!.Supervisor.Foundation, S);
        foreach (var entry in L)
        {
            if (!Platform.IsFolderSeparator(Str.GetLastChar(entry)))
            {
                var F = Filenames.In(S, entry);
                var EXT = Str.New();
                Filenames.WriteExtension(EXT, F);
                if (Str.Len(EXT) > 0)
                {
                    var T = Filenames.In(R.Location, Filenames.GetLeafname(F));
                    f.WriteTo(f.StdOut, "%f -> %f\n", F, T);
                    Preprocessor.Preprocess(f, F, T, null, ML, R, '#', TextEncoding.Utf8);
                }
            }
        }
    }

    private static InbuildRegistry RegistryOf(PreprocessorState pps) => (InbuildRegistry)pps.Specifics!;

    private static FoundationModule FoundationOf(PreprocessorState pps) => RegistryOf(pps).Supervisor.Foundation;

    private static Filename IncludeFile(InbuildRegistry R, TextStream? leafname) =>
        Filenames.In(Pathnames.Down(Pathnames.Down(R.Location, Str.Literal("source")), Str.Literal("include")), leafname);

    /// <summary><c>{include file:I}</c> splices in the file <c>R/source/include/I</c>, unmodified.</summary>
    public static void IncludeExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] parameterValues,
        PreprocessorLoop? loop, TextFilePosition? tfp)
    {
        var R = RegistryOf(pps);
        var prototype = IncludeFile(R, parameterValues[0]);
        TextFiles.Read(R.Supervisor.Foundation, prototype, false, "can't open include file", true, ScanLine, null, pps);
    }

    public static void ScanLine(TextStream line, TextFilePosition tfp, PreprocessorState pps)
    {
        Streams.Copy(pps.Dest, line);
        Streams.PutC('\n', pps.Dest);
    }

    /// <summary><c>{process file:I}</c> splices in the file <c>R/source/include/I</c>, running it through the preprocessor first.</summary>
    public static void ProcessExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] parameterValues,
        PreprocessorLoop? loop, TextFilePosition? tfp)
    {
        var R = RegistryOf(pps);
        var prototype = IncludeFile(R, parameterValues[0]);
        TextFiles.Read(R.Supervisor.Foundation, prototype, false, "can't open include file", true,
            Preprocessor.ScanLine, null, pps);
    }

    /// <summary><c>{include-css platform:P}</c> splices in the standard CSS files for the named platform.</summary>
    public static void CssExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] parameterValues,
        PreprocessorLoop? loop, TextFilePosition? tfp) =>
        IncludeCss(RegistryOf(pps).Supervisor, pps, parameterValues[0]);

    private static void IncludeCss(SupervisorModule s, PreprocessorState pps, TextStream? platform)
    {
        var f = s.Foundation;
        var prototype = s.Html.InstalledFiles.FilenameForPlatform(InstalledFiles.CssSetByPlatformIres, platform);
        f.WriteTo(pps.Dest, "<style type=\"text/css\">\n");
        f.WriteTo(pps.Dest, "<!--\n");
        TextFiles.Read(f, prototype, false, "can't open include file", true, ScanLine, null, pps);
        prototype = s.Html.InstalledFiles.FilenameForPlatform(InstalledFiles.CssForStandardPagesIres, platform);
        TextFiles.Read(f, prototype, false, "can't open include file", true, ScanLine, null, pps);
        f.WriteTo(pps.Dest, "--></style>\n");
    }

    private static JsonValue? SectionsOf(InbuildRegistry R)
    {
        var sections = Json.LookUpObject(R.Roster, Str.Literal("sections"));
        if (sections is null) InternalErrorException.Raise("could not find roster sections");
        return sections;
    }

    private static JsonValue? SubsectionsOf(JsonValue E)
    {
        var subsections = Json.LookUpObject(E, Str.Literal("subsections"));
        if (subsections is null) InternalErrorException.Raise("could not find roster subsections");
        return subsections;
    }

    private static JsonValue? HoldingsOf(JsonValue F)
    {
        var holdings = Json.LookUpObject(F, Str.Literal("holdings"));
        if (holdings is null) InternalErrorException.Raise("could not find roster holdings");
        return holdings;
    }

    private static TextStream Numeral(FoundationModule f, int n)
    {
        var t = Str.New();
        f.WriteTo(t, "%d", n);
        return t;
    }

    /// <summary><c>{sections}</c> ... <c>{end-sections}</c> loops over each section, with <c>{SECTIONID}</c> 0, 1, 2, ...</summary>
    public static void SectionsExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] parameterValues,
        PreprocessorLoop? loop, TextFilePosition? tfp)
    {
        var R = RegistryOf(pps);
        var f = FoundationOf(pps);
        Preprocessor.SetLoopVarName(loop!, Str.Literal("SECTIONID"));
        var i = 0;
        foreach (var _ in SectionsOf(R)!.IfList!)
            Preprocessor.AddLoopIteration(loop!, Numeral(f, i++));
    }

    /// <summary>
    /// <c>{subsections in: SID}</c> ... <c>{end-subsections}</c> loops over the subsections of
    /// a section, with <c>{SUBSECTIONID}</c> counting up through the whole registry.
    /// </summary>
    public static void SubsectionsExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] parameterValues,
        PreprocessorLoop? loop, TextFilePosition? tfp)
    {
        var inId = parameterValues[0];
        var R = RegistryOf(pps);
        var f = FoundationOf(pps);
        Preprocessor.SetLoopVarName(loop!, Str.Literal("SUBSECTIONID"));
        int i = 0, j = 0;
        foreach (var E in SectionsOf(R)!.IfList!)
        {
            var sid = Numeral(f, i++);
            foreach (var _ in SubsectionsOf(E)!.IfList!)
            {
                if (Str.Eq(sid, inId)) Preprocessor.AddLoopIteration(loop!, Numeral(f, j));
                j++;
            }
        }
    }

    /// <summary>
    /// <c>{resources in: SSID}</c> ... <c>{end-resources}</c> loops over the resources in a
    /// subsection, or over all of them if the id is <c>ALL</c>, with <c>{ID}</c>.
    /// </summary>
    public static void ResourcesExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] parameterValues,
        PreprocessorLoop? loop, TextFilePosition? tfp)
    {
        var inId = parameterValues[0];
        var R = RegistryOf(pps);
        var f = FoundationOf(pps);
        Preprocessor.SetLoopVarName(loop!, Str.Literal("ID"));
        int j = 0, k = 0;
        foreach (var E in SectionsOf(R)!.IfList!)
        {
            foreach (var F in SubsectionsOf(E)!.IfList!)
            {
                var ssid = Numeral(f, j++);
                foreach (var _ in HoldingsOf(F)!.IfList!)
                {
                    if (Str.Eq(inId, Str.Literal("ALL")) || Str.Eq(ssid, inId))
                        Preprocessor.AddLoopIteration(loop!, Numeral(f, k));
                    k++;
                }
            }
        }
    }

    /// <summary><c>{section of: ID}</c> produces the SID of the resource's section.</summary>
    public static void SectionExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] parameterValues,
        PreprocessorLoop? loop, TextFilePosition? tfp)
    {
        var R = RegistryOf(pps);
        var section = Str.New();
        var res = ResourceFromTextualId(R, parameterValues[0], section, null);
        if (res is not null) FoundationOf(pps).WriteTo(pps.Dest, "%S", section);
    }

    /// <summary><c>{subsection of: ID}</c> produces the SSID of the resource's subsection.</summary>
    public static void SubsectionExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] parameterValues,
        PreprocessorLoop? loop, TextFilePosition? tfp)
    {
        var R = RegistryOf(pps);
        var subsection = Str.New();
        var res = ResourceFromTextualId(R, parameterValues[0], null, subsection);
        if (res is not null) FoundationOf(pps).WriteTo(pps.Dest, "%S", subsection);
    }

    private static void ResourceFieldExpander(PreprocessorState pps, TextStream?[] parameterValues, string field)
    {
        var R = RegistryOf(pps);
        var res = ResourceFromTextualId(R, parameterValues[0], null, null);
        if (res is not null)
        {
            var value = Json.LookUpObject(res, Str.Literal(field));
            if (value is null) InternalErrorException.Raise("could not find " + field);
            WriteEscaped(FoundationOf(pps), pps.Dest, value!.IfString, parameterValues[1]);
        }
    }

    /// <summary><c>{author of: ID escape: ESC}</c>.</summary>
    public static void AuthorExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] parameterValues,
        PreprocessorLoop? loop, TextFilePosition? tfp) => ResourceFieldExpander(pps, parameterValues, "author");

    /// <summary><c>{title of: ID escape: ESC}</c>.</summary>
    public static void TitleExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] parameterValues,
        PreprocessorLoop? loop, TextFilePosition? tfp) => ResourceFieldExpander(pps, parameterValues, "title");

    /// <summary><c>{version of: ID escape: ESC}</c>.</summary>
    public static void VersionExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] parameterValues,
        PreprocessorLoop? loop, TextFilePosition? tfp) => ResourceFieldExpander(pps, parameterValues, "version");

    /// <summary><c>{summary of: ID escape: ESC}</c>.</summary>
    public static void SummaryExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] parameterValues,
        PreprocessorLoop? loop, TextFilePosition? tfp) => ResourceFieldExpander(pps, parameterValues, "summary");

    /// <summary><c>{forum-thread of: ID}</c> produces the forum thread number, if there is one.</summary>
    public static void ThreadExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] parameterValues,
        PreprocessorLoop? loop, TextFilePosition? tfp)
    {
        var R = RegistryOf(pps);
        var res = ResourceFromTextualId(R, parameterValues[0], null, null);
        if (res is not null)
        {
            var thread = Json.LookUpObject(res, Str.Literal("forum-thread"));
            if (thread is not null) FoundationOf(pps).WriteTo(pps.Dest, "%d", thread.IfInteger);
        }
    }

    /// <summary>
    /// <c>{if-forum-thread for: ID}</c> ... <c>{end-if-forum-thread}</c> expands its material
    /// if the resource has a thread number, as a loop of 0 or 1 terms.
    /// </summary>
    public static void IfForumThreadExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] parameterValues,
        PreprocessorLoop? loop, TextFilePosition? tfp)
    {
        var ofId = parameterValues[0];
        var R = RegistryOf(pps);
        var f = FoundationOf(pps);
        Preprocessor.SetLoopVarName(loop!, Str.Literal("ID"));
        var k = 0;
        foreach (var E in SectionsOf(R)!.IfList!)
            foreach (var F in SubsectionsOf(E)!.IfList!)
                foreach (var G in HoldingsOf(F)!.IfList!)
                {
                    var id = Numeral(f, k++);
                    if (Str.Eq(id, ofId))
                    {
                        var thread = Json.LookUpObject(G, Str.Literal("forum-thread"));
                        if (thread is not null) Preprocessor.AddLoopIteration(loop!, id);
                    }
                }
    }

    /// <summary><c>{section-mark of: SID}</c>.</summary>
    public static void SectionMarkExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] parameterValues,
        PreprocessorLoop? loop, TextFilePosition? tfp)
    {
        var R = RegistryOf(pps);
        var mark = Str.New();
        var section = SectionFromTextualId(R, parameterValues[0], mark);
        if (section is not null) FoundationOf(pps).WriteTo(pps.Dest, "%S", mark);
    }

    /// <summary><c>{section-title of: SID}</c>.</summary>
    public static void SectionTitleExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] parameterValues,
        PreprocessorLoop? loop, TextFilePosition? tfp)
    {
        var R = RegistryOf(pps);
        var section = SectionFromTextualId(R, parameterValues[0], null);
        if (section is not null)
        {
            var title = Json.LookUpObject(section, Str.Literal("title"));
            if (title is null) InternalErrorException.Raise("could not find title", "inbuild/supervisor-module/Chapter 2/Registries.w", 475);
            FoundationOf(pps).WriteTo(pps.Dest, "%S", title!.IfString);
        }
    }

    /// <summary><c>{subsection-mark of: SID}</c>.</summary>
    public static void SubsectionMarkExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] parameterValues,
        PreprocessorLoop? loop, TextFilePosition? tfp)
    {
        var R = RegistryOf(pps);
        var mark = Str.New();
        var subsection = SubsectionFromTextualId(R, parameterValues[0], null, mark);
        if (subsection is not null) FoundationOf(pps).WriteTo(pps.Dest, "%S", mark);
    }

    /// <summary><c>{subsection-title of: SID}</c>.</summary>
    public static void SubsectionTitleExpander(PreprocessorMacro mm, PreprocessorState pps, TextStream?[] parameterValues,
        PreprocessorLoop? loop, TextFilePosition? tfp)
    {
        var R = RegistryOf(pps);
        var subsection = SubsectionFromTextualId(R, parameterValues[0], null, null);
        if (subsection is not null)
        {
            var title = Json.LookUpObject(subsection, Str.Literal("title"));
            if (title is null) InternalErrorException.Raise("could not find title", "inbuild/supervisor-module/Chapter 2/Registries.w", 503);
            FoundationOf(pps).WriteTo(pps.Dest, "%S", title!.IfString);
        }
    }

    // ------------------------------------------------------------------------
    // Escapology

    /// <summary>
    /// Writes text with an escape applied: <c>quotes</c> puts a backslash before single
    /// quotation marks, <c>spaces</c> writes spaces as <c>%20</c>, <c>both</c> does both,
    /// and <c>neither</c> (or none) does neither.
    /// </summary>
    public static void WriteEscaped(FoundationModule f, TextStream? OUT, TextStream? text, TextStream? escape)
    {
        var quotes = Str.Eq(escape, Str.Literal("quotes"));
        var spaces = Str.Eq(escape, Str.Literal("spaces"));
        var both = Str.Eq(escape, Str.Literal("both"));
        if (quotes || spaces || both)
        {
            for (var i = 0; i < Str.Len(text); i++)
            {
                var c = Str.GetAt(text, i);
                if (c == '\'' && (quotes || both))
                {
                    Streams.PutC('\\', OUT);
                    Streams.PutC('\'', OUT);
                }
                else if (c == ' ' && (spaces || both))
                {
                    f.WriteTo(OUT, "%%20");
                }
                else
                {
                    Streams.PutC(c, OUT);
                }
            }
        }
        else if (Str.Eq(escape, Str.Literal("neither")) || Str.Len(escape) == 0)
        {
            f.WriteTo(OUT, "%S", text);
        }
        else
        {
            f.WriteTo(f.StdErr, "error: no such escape as '%S'\n", escape);
        }
    }

    // ------------------------------------------------------------------------
    // Looking up by textual ID

    /// <summary>
    /// The JSON object for a resource ID, writing the SID of its section and the SSID of
    /// its subsection; or null, after printing an error.
    /// </summary>
    public static JsonValue? ResourceFromTextualId(InbuildRegistry? R, TextStream? id, TextStream? sectionId,
        TextStream? subsectionId)
    {
        if (R is null || R.Roster is null) InternalErrorException.Raise("bad registry", "inbuild/supervisor-module/Chapter 2/Registries.w", 564);
        var f = R!.Supervisor.Foundation;
        int i = 0, j = 0, k = 0;
        foreach (var E in SectionsOf(R)!.IfList!)
        {
            foreach (var F in SubsectionsOf(E)!.IfList!)
            {
                foreach (var G in HoldingsOf(F)!.IfList!)
                {
                    if (Str.Eq(id, Numeral(f, k)))
                    {
                        f.WriteTo(sectionId, "%d", i);
                        f.WriteTo(subsectionId, "%d", j);
                        return G;
                    }
                    k++;
                }
                j++;
            }
            i++;
        }
        f.WriteTo(f.StdErr, "error: no such resource ID as '%S'\n", id);
        return null;
    }

    /// <summary>The section with a SID, writing its mark (1, 2, 3, ...); or null, after printing an error.</summary>
    public static JsonValue? SectionFromTextualId(InbuildRegistry? R, TextStream? sid, TextStream? mark)
    {
        if (R is null || R.Roster is null) InternalErrorException.Raise("bad registry", "inbuild/supervisor-module/Chapter 2/Registries.w", 605);
        var f = R!.Supervisor.Foundation;
        var i = 0;
        foreach (var E in SectionsOf(R)!.IfList!)
        {
            if (Str.Eq(sid, Numeral(f, i)))
            {
                f.WriteTo(mark, "%d", i + 1);
                return E;
            }
            i++;
        }
        f.WriteTo(f.StdErr, "error: no such section ID as '%S'\n", sid);
        return null;
    }

    /// <summary>
    /// The subsection with a SSID, writing the mark of its section and its own mark (1.1,
    /// 1.2, ..., 2.1, ...); or null, after printing an error.
    /// </summary>
    public static JsonValue? SubsectionFromTextualId(InbuildRegistry? R, TextStream? ssid, TextStream? mark,
        TextStream? submark)
    {
        if (R is null || R.Roster is null) InternalErrorException.Raise("bad registry", "inbuild/supervisor-module/Chapter 2/Registries.w", 633);
        var f = R!.Supervisor.Foundation;
        int i = 0, j = 0;
        foreach (var E in SectionsOf(R)!.IfList!)
        {
            var x = 1;
            foreach (var F in SubsectionsOf(E)!.IfList!)
            {
                if (Str.Eq(ssid, Numeral(f, j)))
                {
                    f.WriteTo(mark, "%d", i + 1);
                    f.WriteTo(submark, "%d.%d", i + 1, x);
                    return F;
                }
                j++;
                x++;
            }
            i++;
        }
        f.WriteTo(f.StdErr, "error: no such subsection ID as '%S'\n", ssid);
        return null;
    }

    // ------------------------------------------------------------------------
    // Simpler preprocessing

    /// <summary>
    /// Preprocesses <paramref name="F"/> to <paramref name="T"/>, using a platform variant
    /// of <paramref name="F"/> (such as <c>bananas-wii.html</c>) if one exists.
    /// </summary>
    public static void PreprocessHtml(SupervisorModule s, Filename T, Filename F, TextStream? platform)
    {
        var f = s.Foundation;
        var ML = new List<PreprocessorMacro>();
        Preprocessor.NewMacro(f, ML, Str.Literal("include-css"), Str.Literal("?platform: PLATFORM"),
            (mm, pps, parameterValues, loop, tfp) => PreprocessCssExpander(s, pps, parameterValues), null);
        var variant = Str.New();
        Filenames.WriteUnextendedLeafname(variant, F);
        f.WriteTo(variant, "-%S", platform);
        Filenames.WriteExtension(variant, F);
        var variantF = Filenames.In(Filenames.Up(F), variant);
        if (TextFiles.Exists(s.Foundation, variantF)) F = variantF;
        f.WriteTo(f.StdOut, "%f -> %f\n", F, T);
        Preprocessor.Preprocess(f, F, T, null, ML, platform, '#', TextEncoding.Utf8);
    }

    private static void PreprocessCssExpander(SupervisorModule s, PreprocessorState pps, TextStream?[] parameterValues)
    {
        var platform = parameterValues[0];
        if (Str.Len(platform) == 0) platform = (TextStream?)pps.Specifics;
        IncludeCss(s, pps, platform);
    }
}
