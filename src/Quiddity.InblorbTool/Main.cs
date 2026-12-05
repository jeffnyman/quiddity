// Ported from Inform 7, inblorb: Chapter 1/Main.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.InblorbTool;

/// <summary>
/// The <c>inblorb</c> tool: it reads a blurb file of release instructions, writes a Blorb
/// file, and releases any other material asked for (a website, an in-browser interpreter,
/// the source text, and so on). One object is one run of the tool, holding what upstream
/// keeps in globals, so a run can be made in-process, as the tests do. Upstream's sections
/// are the parts of this partial class, one per file; a function <c>Prefix::name</c> is
/// the method <c>Name</c>, with the prefix kept where names would clash.
/// </summary>
public sealed partial class InblorbTool
{
    /// <summary>What the tool says about itself: its name in messages, and its <c>-version</c>.</summary>
    public static readonly ToolIdentity Identity = new("inblorb", "inblorb", "4.1", "Duralumin", "");

    private const int VerboseClsw = 7;
    private const int ProjectClsw = 8;

    private readonly FoundationModule f;

    // Some globals: the HTML and Javascript points where the platforms differ
    private string fontTag = "size=2";
    private readonly string javascriptPrelude = "javascript:window.Project.";
    private bool escapeOpenUrl;

    /// <summary>No platform escapes spaces for <c>fileUrl</c>; upstream keeps the setting anyway.</summary>
    private readonly bool escapeFileUrl = false;
    private bool reverseSlashOpenUrl, reverseSlashFileUrl;

    private int errorCount;
    private int warningCount;

    private bool verboseMode;

    private int blorbFileSize;
    private int noPicturesIncluded;
    private int noSoundsIncluded;
    private int noDataFilesIncluded;
    private int htmlPagesCreated;
    private int sourceHtmlPagesCreated;
    private int soundResourceNum = 3;
    private int pictureResourceNum = 1;
    private int dataFileResourceNum = 1;

    private bool useCssCodeStyles;
    private Pathname? projectFolder;
    private Pathname? releaseFolder;
    private Filename? statusTemplate;
    private Filename? statusFile;
    private bool coverExists;
    private bool defaultCoverUsed;
    private bool coverIsInJpegFormat = true;

    private Filename? blurbFilename;
    private Filename? blorbFilename;
    private int bareWords;

    private InblorbTool(FoundationModule f) => this.f = f;

    /// <summary>Runs the tool from the console, as its executable does.</summary>
    public static int Main(string[] args)
    {
        var f = FoundationModule.ForConsole(Identity, args);
        return Run(f, args);
    }

    /// <summary>
    /// Runs the tool with the given arguments (excluding the program name), writing to
    /// <paramref name="f"/>'s streams, and returns the exit code. Relative filenames are
    /// taken from the process's current directory, as upstream's are.
    /// </summary>
    public static int Run(FoundationModule f, IReadOnlyList<string> args)
    {
        var tool = new InblorbTool(f);
        int code;
        try
        {
            code = tool.Execute(args);
        }
        catch (Exception e) when (e is FatalErrorException or InternalErrorException)
        {
            code = f.ExitCodeFor(e);
        }
        f.End();
        return code;
    }

    private int Execute(IReadOnlyList<string> args)
    {
        blurbFilename = Filenames.In(null, Str.Literal("Release.blurb"));
        blorbFilename = Filenames.In(null, Str.Literal("story.zblorb"));

        // Make the default settings
        releaseFolder = null;
        projectFolder = null;
        statusFile = null;
        statusTemplate = null;

        ParseCommandLineArguments(args);

        PlaceholdersInitialise();
        if (blurbFilename is not null)
        {
            PrintBanner();
            ParseBlurbFile(blurbFilename);
            WriteBlorbFile(blorbFilename);
            CreateRequestedMaterial();
            PrintReport();
        }

        if (errorCount > 0) return 1;
        return 0;
    }

    private void ParseCommandLineArguments(IReadOnlyList<string> args)
    {
        // Read the command-line switches
        var cl = f.CommandLine;
        cl.DeclareHeading("inblorb: a releaser and packager for IF story files\n\n"
            + "usage: inblorb [-options] [blurbfile [blorbfile]]\n");
        cl.DeclareBooleanSwitch(VerboseClsw, "verbose", 1, "print running notes on what's happening", false);
        cl.DeclareSwitch(ProjectClsw, "project", 2, "work within Inform project X");

        bareWords = 0;
        cl.Read(args, Switch, Bareword);

        if (projectFolder is not null)
        {
            if (bareWords > 0) f.Errors.Fatal("if -project is used, no other filenames should be given");
            blurbFilename = Filenames.In(projectFolder, Str.Literal("Release.blurb"));
            var build = Pathnames.Down(projectFolder, Str.Literal("Build"));
            blorbFilename = Filenames.In(build, Str.Literal("output.zblorb"));
        }
        else
        {
            if (bareWords == 0) blurbFilename = null;
        }

        // Set platform-dependent HTML and Javascript variables
        if (f.PlatformName != "windows")
        {
            fontTag = "face=\"lucida grande,geneva,arial,tahoma,verdana,helvetica,helv\" size=2";
            escapeOpenUrl = true;
        }
        else
        {
            reverseSlashOpenUrl = true;
            reverseSlashFileUrl = true;
        }

        if (verboseMode)
            f.Print("! Blurb in: <%f>\n! Blorb out: <%f>\n", blurbFilename, blorbFilename);
    }

    private void Switch(int id, int val, TextStream? arg)
    {
        switch (id)
        {
            case VerboseClsw: verboseMode = val != 0; break;
            case ProjectClsw: projectFolder = Pathnames.FromText(arg); break;
            default: InternalErrorException.Raise("unimplemented switch"); break;
        }
    }

    private void Bareword(int id, TextStream opt)
    {
        bareWords++;
        switch (bareWords)
        {
            case 1: blurbFilename = Filenames.FromText(opt); break;
            case 2: blorbFilename = Filenames.FromText(opt); break;
            default: f.Errors.Fatal("bad command line usage (see -help)"); break;
        }
    }

    private static readonly string[] Weekdays =
        ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];

    private static readonly string[] Months =
        ["January", "February", "March", "April", "May", "June",
         "July", "August", "September", "October", "November", "December"];

    /// <summary>Sets the placeholders for the year, date and time the tool runs at.</summary>
    private void InitialiseTimeVariables()
    {
        var present = f.Time.Present;
        var datestamp = Str.New();
        var infocom = Str.New();
        var timestamp = Str.New();
        PlaceholdersSetToNumber(Str.Literal("YEAR"), present.Year);
        f.WriteTo(datestamp, "%s %d %s %d", Weekdays[(int)present.DayOfWeek],
            present.Day, Months[present.Month - 1], present.Year);
        f.WriteTo(infocom, "%02d%02d%02d", present.Year - 2000, present.Month, present.Day);
        f.WriteTo(timestamp, "%02d:%02d.%02d", present.Hour, present.Minute, present.Second);
        PlaceholdersSetTo(Str.Literal("DATESTAMP"), datestamp, 0);
        PlaceholdersSetTo(Str.Literal("INFOCOMDATESTAMP"), infocom, 0);
        PlaceholdersSetTo(Str.Literal("TIMESTAMP"), timestamp, 0);
    }

    private void PrintBanner()
    {
        var ver = Str.New();
        f.WriteTo(ver, "inblorb ");
        if (f.Time.Fixed) f.WriteTo(ver, "99.99");
        else f.WriteTo(ver, "4.1");
        f.Print("! %S [executing on %S at %S]\n",
            ver, PlaceholdersRead(Str.Literal("DATESTAMP")), PlaceholdersRead(Str.Literal("TIMESTAMP")));
        f.Print("! The blorb spell (safely protect a small object ");
        f.Print("as though in a strong box).\n");
    }

    /// <summary>
    /// The concluding banner, and the placeholders needed to make the status page, which
    /// is then made if one was asked for.
    /// </summary>
    private void PrintReport()
    {
        if (errorCount + warningCount > 0)
        {
            if (warningCount == 0) f.Print("! Completed: %d error(s)\n", errorCount);
            else if (errorCount == 0) f.Print("! Completed: %d warning(s)\n", warningCount);
            else f.Print("! Completed: %d error(s), %d warning(s)\n", errorCount, warningCount);
        }
        SetPlaceholdersForTheStatusPage();
        if (statusTemplate is not null) WebCopy(statusTemplate, statusFile);
    }

    private void SetPlaceholdersForTheStatusPage()
    {
        if (Str.Eq(PlaceholdersRead(Str.Literal("IFID")), Str.Literal("00000000-0000-0000-0000-000000000000")))
        {
            BlorbWarningS(
                "This story has no proper IFID (Interactive Fiction ID), a unique number "
                + "to identify it: it only has the IFID '00000000-0000-0000-0000-000000000000', "
                + "which likely means that Inform could not find an IFID for it. It's a bad "
                + "idea to release a story into the wild with this IFID, which is intended "
                + "only for throwaway test projects. You might want to 'Use project IFID of \"...\"' "
                + "in the source text, if you can generate your own IFID, or else use your "
                + "Inform app to generate one.");
        }

        if (errorCount > 0)
        {
            PlaceholdersSetTo(Str.Literal("CBLORBSTATUS"), Str.Literal("Failed"), 0);
            PlaceholdersSetTo(Str.Literal("CBLORBSTATUSLOW"), Str.Literal("failed"), 0);
            PlaceholdersSetTo(Str.Literal("CBLORBSTATUSIMAGE"), Str.Literal("inform:/outcome_images/cblorb_failed.png"), 0);
            PlaceholdersSetTo(Str.Literal("CBLORBSTATUSTEXT"),
                Str.Literal("Inform translated your source text as usual, to manufacture a 'story "
                    + "file': all of that worked fine. But the Release then went wrong, for "
                    + "the following reason:<p><ul>[CBLORBERRORS]</ul>"), 0);
            if (warningCount > 0)
                PlaceholdersAppendTo(Str.Literal("CBLORBSTATUSTEXT"),
                    Str.Literal("<p><b>Warning:</b></p><ul>[CBLORBWARNINGS]</ul>"));
        }
        else
        {
            if (warningCount > 0)
            {
                PlaceholdersSetTo(Str.Literal("CBLORBSTATUS"), Str.Literal("Succeeded (but with warnings)"), 0);
                PlaceholdersSetTo(Str.Literal("CBLORBSTATUSLOW"), Str.Literal("succeeded"), 0);
                PlaceholdersAppendTo(Str.Literal("CBLORBSTATUSTEXT"),
                    Str.Literal("<p><b>Warning:</b></p><ul>[CBLORBWARNINGS]</ul>"));
                PlaceholdersSetTo(Str.Literal("CBLORBERRORS"), Str.Literal("Only warnings occurred"), 0);
                PlaceholdersSetTo(Str.Literal("CBLORBSTATUSTEXT"),
                    Str.Literal("The release did succeed, <b>but with warnings</b>:</p><ul>[CBLORBWARNINGS]</ul><p>"), 0);
            }
            else
            {
                PlaceholdersSetTo(Str.Literal("CBLORBSTATUS"), Str.Literal("Succeeded"), 0);
                PlaceholdersSetTo(Str.Literal("CBLORBSTATUSLOW"), Str.Literal("succeeded"), 0);
                PlaceholdersSetTo(Str.Literal("CBLORBERRORS"), Str.Literal("No problems occurred"), 0);
                PlaceholdersSetTo(Str.Literal("CBLORBSTATUSTEXT"), Str.Literal("All went well. "), 0);
            }
            PlaceholdersSetTo(Str.Literal("CBLORBSTATUSIMAGE"), Str.Literal("file://[SMALLCOVER]"), 0);
            PlaceholdersAppendTo(Str.Literal("CBLORBSTATUSTEXT"),
                Str.Literal("I've put the released material into the 'Release' subfolder "
                    + "of the Materials folder for the project: you can take a look with "
                    + "the menu option <b>Release &gt; Open Materials Folder</b> or by clicking "
                    + "the blue folders above.<p>"
                    + "Releases can range in size from a single blorb file to a medium-sized website. "
                    + "Here's what we currently have:<p>"));
            ReportRequestedMaterial(Str.Literal("CBLORBSTATUSTEXT"));
        }
        f.Print("! Completed");
        if (warningCount > 0) f.Print(" with %d warning%s", warningCount, warningCount == 1 ? "" : "s");
        if (blorbFileSize > 0)
        {
            PlaceholdersSetToNumber(Str.Literal("BLORBFILESIZE"), blorbFileSize / 1024);
            PlaceholdersSetToNumber(Str.Literal("BLORBFILEPICTURES"), noPicturesIncluded);
            PlaceholdersSetToNumber(Str.Literal("BLORBFILESOUNDS"), noSoundsIncluded);
            PlaceholdersSetToNumber(Str.Literal("BLORBFILEDATAFILES"), noDataFilesIncluded);
            f.Print(": wrote blorb file with ");
            f.Print("%d picture(s), %d sound(s), %d data file(s)\n",
                noPicturesIncluded, noSoundsIncluded, noDataFilesIncluded);
        }
        else
        {
            PlaceholdersSetToNumber(Str.Literal("BLORBFILESIZE"), 0);
            PlaceholdersSetToNumber(Str.Literal("BLORBFILEPICTURES"), 0);
            PlaceholdersSetToNumber(Str.Literal("BLORBFILESOUNDS"), 0);
            PlaceholdersSetToNumber(Str.Literal("BLORBFILEDATAFILES"), 0);
            f.Print(": no blorb output requested\n");
        }
        if (statusTemplate is not null)
        {
            PlaceholdersSetTo(Str.Literal("PLATFORMCSS"), Str.Literal(""), 0);
            ApplyCss(Filenames.Up(statusTemplate), Str.Literal("platform"));
            ApplyCss(Filenames.Up(statusTemplate), Str.Literal("main"));
        }
    }

    /// <summary>Appends a CSS file, in a platform-specific form if there is one, to [PLATFORMCSS].</summary>
    private void ApplyCss(Pathname? cssPath, TextStream leaf)
    {
        var platformVariation = Str.New();
        f.WriteTo(platformVariation, "%s-%S.css", f.PlatformName, leaf);
        var cssFilename = Filenames.In(cssPath, platformVariation);
        if (!TextFiles.Exists(f, cssFilename))
        {
            Str.Clear(platformVariation);
            f.WriteTo(platformVariation, "%S.css", leaf);
            cssFilename = Filenames.In(cssPath, platformVariation);
        }
        if (TextFiles.Exists(f, cssFilename))
        {
            var css = Str.New();
            TextFiles.Read(f, cssFilename, false, "can't open css file", true,
                (line, tfp, str) => f.WriteTo(str, "%S\n", line), null, css);
            PlaceholdersAppendTo(Str.Literal("PLATFORMCSS"), css);
        }
    }
}
