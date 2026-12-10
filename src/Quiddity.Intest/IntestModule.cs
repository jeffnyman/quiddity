// Ported from intest: Chapter 1/Main.w and Chapter 1/Command Line Arguments.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Arch;
using Quiddity.Foundation;

namespace Quiddity.Intest;

/// <summary>
/// The instructions intest is given, probably at the command line, about what to do on
/// this run (upstream's <c>intest_instructions</c>).
/// </summary>
public sealed class IntestInstructions
{
    public bool ColoursSwitch { get; set; } = true;
    public bool HashingSwitch { get; set; } = true;
    public bool VerboseSwitch { get; set; }
    public bool PurgeSwitch { get; set; }
    public bool HistorySwitch { get; set; } = true;
    public int ThreadsAvailable { get; set; } = Environment.ProcessorCount;
    internal Recipe? CompilingRecipe { get; set; }
    public List<TestSource> SearchPath { get; } = [];
    public List<ActionItem> ToDoList { get; } = [];
    public bool ImpliedRecipeFile { get; set; } = true;
    public bool ExtensionMode { get; init; }
    public Pathname? Home { get; init; }
    public Pathname? GroupsFolder { get; set; }
    public HashSet<string> SingularCaseNames { get; } = new(StringComparer.Ordinal);
    public Pathname? InternalPath { get; set; }
    public Filename? ResultsFile { get; set; }
    public TextStream? ResultsStream { get; set; }
    public Pathname? Workspace { get; set; }
}

/// <summary>
/// A run of intest, Inform's test runner (upstream's <c>intest</c> tool and its global
/// state): it reads recipes, written in the Delia language, and test cases, and carries
/// out actions such as <c>-test</c>, <c>-bless</c>, <c>-rebless</c> and <c>-curse</c> on
/// them. The commands the recipes run go to the foundation's shell executor, so a host
/// can run the tools they name in-process. This is the part of intest the Inform apps
/// use: extension mode, in which the "project" is an extension in directory format, its
/// examples and tests are the cases, and the recipes are Inform's own
/// (<c>Internal/Delia</c>); but other projects can be tested too.
/// </summary>
public sealed class IntestModule
{
    public static readonly ToolIdentity Identity = new("intest", "intest", "2.2.0", "", "");

    /// <summary>A run, writing to <paramref name="foundation"/>'s streams and running commands through its shell.</summary>
    /// <param name="installation">
    /// Where intest takes itself to be installed: its default workspace is
    /// <c>Workspace</c> there. By default, the program's own directory.
    /// </param>
    public IntestModule(FoundationModule foundation, Pathname? installation = null)
    {
        F = foundation;
        Installation = installation ??
            Pathnames.FromText(Str.NewFromWideString(Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory).Replace('\\', '/')));
        Arch = new ArchModule(foundation);
        Differ = new Differ(foundation);
        Skeins = new Skeins(foundation, Differ);
        Globals = new Globals(this);
        Delia = new Delia(this);
        RecipeFiles = new RecipeFiles(this);
        Extractor = new Extractor(this);
        Tester = new Tester(this);
        Actions = new Actions(this);
        Scheduler = new Scheduler(this);
    }

    public FoundationModule F { get; }

    public Pathname? Installation { get; }

    /// <summary>The project being tested (upstream's <c>home_project</c>).</summary>
    public Pathname? HomeProject { get; private set; }

    public ArchModule Arch { get; }
    public Differ Differ { get; }
    public Skeins Skeins { get; }
    public Globals Globals { get; }
    public Delia Delia { get; }
    public RecipeFiles RecipeFiles { get; }
    public Extractor Extractor { get; }
    public Tester Tester { get; }
    public Actions Actions { get; }
    public Scheduler Scheduler { get; }

    private const int PurgeClsw = 100, SetClsw = 101, HistoryClsw = 102, ColoursClsw = 103, HashingClsw = 104,
        VerboseClsw = 105, ThreadsClsw = 106, InternalClsw = 107, ResultsClsw = 108, WorkspaceClsw = 109;

    /// <summary>
    /// Runs intest with the given arguments (excluding the program name), returning its
    /// exit code: 0 if no errors were reported (a test failing is not an error), 1 if some
    /// were, and 2 after a fatal error.
    /// </summary>
    public static int Run(FoundationModule f, IReadOnlyList<string> arguments, Pathname? installation = null)
    {
        var m = new IntestModule(f, installation);
        try
        {
            return m.Main(arguments);
        }
        catch (FatalErrorException e)
        {
            return e.ExitCode;
        }
        finally
        {
            Streams.Flush(f.StdOut);
            Streams.Flush(f.StdErr);
        }
    }

    private TextStream? results;

    private int Main(IReadOnlyList<string> arguments)
    {
        // Soak up the command line contents, allowing a doubled dash as a single one
        var argv = new List<TextStream> { Str.NewFromWideString("intest") };
        foreach (var a in arguments) argv.Add(Str.NewFromWideString(a.StartsWith("--", StringComparison.Ordinal) ? a[1..] : a));
        if (argv.Count == 1) argv.Add(Str.NewFromWideString("-help"));

        // Work out what the home project is
        var extensionMode = false;
        var start = 0;
        if (Str.EqWideString(argv[1], "-from") && argv.Count >= 3)
        {
            HomeProject = Pathnames.FromText(argv[2]);
            start = 2;
        }
        else if (Str.GetFirstChar(argv[1]) != '-')
        {
            HomeProject = Pathnames.FromText(argv[1]);
            start = 1;
        }
        argv.RemoveRange(1, start);
        var d = Pathnames.DirectoryName(HomeProject);
        if (Str.IncludesAt(d, Str.Len(d) - 5, Str.NewFromWideString(".i7xd"))) extensionMode = true;

        var home = HomeProject;
        if (!extensionMode)
        {
            home = Pathnames.Down(home, Str.NewFromWideString("Tests"));
            if (!Directories.Exists(F, home))
            {
                var dn = Pathnames.DirectoryName(HomeProject);
                if (Str.IncludesAt(dn, Str.Len(dn) - 3, Str.NewFromWideString("Kit")))
                {
                    extensionMode = true;
                    home = Pathnames.Up(home);
                }
            }
        }

        // Quiddity: the command history (Historian::research) is not kept. In extension
        // mode upstream never writes it, so its only effect would be to substitute failed
        // cases for numbers, of which, with no history, there are none.
        var mr = new MatchResults();
        for (var i = 1; i < argv.Count; i++)
            if (Regexp.Match(mr, argv[i], "%d+"))
                F.Errors.FatalWithText("no test case of that number (try '?'): %S", argv[i]);

        if (F.Errors.ProblemCount == 0)
        {
            Globals.CreatePlatform(home);
            Globals.CreateInternal();
            var args = ReadInstructions(argv, home, extensionMode);
            if (HomeProject is not null && F.Errors.ProblemCount == 0)
            {
                if (args.PurgeSwitch) Tester.PurgeAllWorkAreas(args.ThreadsAvailable);
                if (args.VerboseSwitch)
                {
                    F.Shell.Verbose();
                    Tester.Verbose = true;
                }
                Differ.ColourUsage = args.ColoursSwitch;
                if (args.VerboseSwitch)
                {
                    F.Print("Platform is '%s'\n", F.PlatformName);
                    F.Print("Installation path is %p\n", Installation);
                    F.Print("Available core count: %d\n", Environment.ProcessorCount);
                }
                Globals.CreateWorkspace(args.Workspace, args.InternalPath);

                if (args.ResultsFile is { } resultsFile)
                {
                    if (args.InternalPath is null) F.Errors.Fatal("if '-results' is used, so must '-internal' be");
                    results = Streams.OpenToFile(F, resultsFile, TextEncoding.Utf8);
                    if (results is null) F.Errors.FatalWithFile("unable to open results file: %f", resultsFile);
                    args.ResultsStream = results;
                    var models = Pathnames.Down(args.InternalPath, Str.NewFromWideString("HTML"));
                    F.Html.Header(results, Str.NewFromWideString("Testing"),
                        FilenameByPlatform(models, "platform.css"),
                        FilenameByPlatform(models, "main.css"),
                        FilenameByPlatform(models, "main.js"),
                        null, null);
                    F.Html.Open(results, "h1");
                    F.WriteTo(results, "Intest Report");
                    F.Html.Close(results, "h1");
                }
                try
                {
                    Actions.Perform(F.StdOut, args);
                    if (results is not null) F.Html.Footer(results);
                }
                finally
                {
                    // as upstream's file is flushed when the program exits, even after a fatal error
                    Streams.Close(results);
                    results = null;
                }
            }
        }
        return F.Errors.ProblemCount == 0 ? 0 : 1;
    }

    /// <summary>Upstream's <c>Main::filename_by_platform</c>, borrowed from Inform's <c>html</c> module.</summary>
    private Filename FilenameByPlatform(Pathname models, string leafname)
    {
        var file = Filenames.In(models, Str.NewFromWideString(F.PlatformName + "-" + leafname));
        if (!TextFiles.Exists(F, file)) file = Filenames.In(models, Str.NewFromWideString(leafname));
        return file;
    }

    // ------------------------------------------------------------------------
    // Command line arguments

    private IntestInstructions ReadInstructions(List<TextStream> argv, Pathname? home, bool extensionMode)
    {
        var cl = F.CommandLine;
        cl.DeclareHeading(
            "This is intest, a command-line tool for testing command-line tools\n\n" +
            "intest PROJECT OPTIONS -using RECIPEFILE -do INSTRUCTIONS\n\n" +
            "PROJECT is the home folder of the project to be tested\n\n" +
            "-using RECIPEFILE tells intest where to find test recipes: default\n" +
            "is PROJECT/Tests/PROJECT.intest\n\n" +
            "-do INSTRUCTIONS tells intest what to do with its tests:\n" +
            "    ACTION CASE1 CASE2 ... performs the given action, which may be:\n" +
            "    -test (default), -show, -curse, -bless, -rebless, -open, -show-i6\n" +
            "    CASEs can be identified by name, or by 'all', 'cases', 'problems', etc.\n" +
            "    a bare number as a CASE means this case number in the command history\n\n" +
            "'intest ?' shows the command history; 'intest ?N' repeats command N from it\n\n" +
            "OPTIONS are as follows:\n");
        cl.DeclareSwitch(PurgeClsw, "purge", 1, "delete any extraneous files from the intest workspace on disc");
        cl.DeclareSwitch(SetClsw, "set", 2, "set a global variable, e.g., -set '$$magic = XYZZY'");
        cl.DeclareBooleanSwitch(HistoryClsw, "history", 1, "use command history", true);
        cl.DeclareBooleanSwitch(ColoursClsw, "colours", 1, "show discrepancies in red and green using terminal emulation", true);
        cl.DeclareBooleanSwitch(HashingClsw, "hashing", 1,
            "terminate tests early at a hash point in recipe if hashes on files match", true);
        cl.DeclareBooleanSwitch(VerboseClsw, "verbose", 1, "print out all shell commands issued", false);
        cl.DeclareNumericalSwitch(ThreadsClsw, "threads", 1, "use X independent threads to test");
        cl.DeclareSwitch(InternalClsw, "internal", 2, "use X as the internal Inform distribution resources");
        cl.DeclareSwitch(ResultsClsw, "results", 2, "write an HTML results page to filename X for use in the Inform apps");
        cl.DeclareSwitch(WorkspaceClsw, "workspace", 2, "use directory X (which must exist) for temporary file storage");

        var args = new IntestInstructions { Home = home, ExtensionMode = extensionMode };

        // Divide the tokens into "using" and "do" blocks
        int i, blockMode = 0, blockFrom = -1;
        const int usingBlock = 1, doBlock = 2;
        for (i = 1; i < argv.Count; i++)
        {
            var opt = argv[i];
            int nextBlockMode = 0, nextBlockFrom = -1;
            if (Str.EqWideString(opt, "-using")) { nextBlockMode = usingBlock; nextBlockFrom = i + 1; }
            else if (Str.EqWideString(opt, "-do")) { nextBlockMode = doBlock; nextBlockFrom = i + 1; }
            else if (i == 1) { nextBlockMode = doBlock; nextBlockFrom = i; }
            if (nextBlockMode != 0)
            {
                CompleteBlock(args, argv, blockMode, blockFrom, i, home);
                blockMode = nextBlockMode;
                blockFrom = nextBlockFrom;
            }
        }
        CompleteBlock(args, argv, blockMode, blockFrom, i, home);
        return args;
    }

    private void CompleteBlock(IntestInstructions args, List<TextStream> argv, int blockMode, int blockFrom, int i,
        Pathname? home)
    {
        switch (blockMode)
        {
            case 1:
                RecipeFiles.ReadUsingInstructions(args, blockFrom, i, argv, home);
                args.ImpliedRecipeFile = false;
                break;
            case 2:
                var midway = ReadSwitches(args, blockFrom, i, argv);
                if (midway < i)
                {
                    if (args.ImpliedRecipeFile)
                    {
                        Filename file;
                        if (args.ExtensionMode)
                        {
                            var p = Globals.ToPathname("internal");
                            p = Pathnames.Down(p, Str.NewFromWideString("Delia"));
                            file = Filenames.In(p, Str.NewFromWideString("extension.intest"));
                        }
                        else
                        {
                            var sfn = Str.New();
                            F.WriteTo(sfn, "%S.intest", Pathnames.DirectoryName(Pathnames.Up(args.Home)));
                            file = Filenames.In(args.Home, sfn);
                        }
                        RecipeFiles.Read(file, args, null);
                        args.ImpliedRecipeFile = false;
                    }
                    Actions.ReadDoInstructions(args, midway, i, argv);
                }
                break;
        }
    }

    /// <summary>
    /// Reads and acts on the foundation-style switches at the front of a do block, such as
    /// <c>-threads=4 -no-colours</c>; returns where the rest of the block begins.
    /// </summary>
    private int ReadSwitches(IntestInstructions args, int fromArgN, int toArgN, List<TextStream> argv)
    {
        var mr = new MatchResults();
        for (var i = fromArgN; i < toArgN; i++)
        {
            var opt = argv[i];
            var arg = i + 1 < toArgN ? argv[i + 1] : null;
            if (!Regexp.Match(mr, opt, "-+(%c*)")) return i;
            var n = F.CommandLine.ReadPair(mr.Exp[0], arg, (id, val, text) => Respond(args, id, val, text));
            if (n > 0) i += n - 1;
            else return i;
        }
        return toArgN;
    }

    private void Respond(IntestInstructions args, int id, int val, TextStream? arg)
    {
        switch (id)
        {
            case PurgeClsw: args.PurgeSwitch = true; return;
            case HistoryClsw: args.HistorySwitch = val != 0; return;
            case HashingClsw: args.HashingSwitch = val != 0; return;
            case ColoursClsw: args.ColoursSwitch = val != 0; return;
            case VerboseClsw: args.VerboseSwitch = val != 0; return;
            case ThreadsClsw:
                if (val < 1 || val > Scheduler.MaxThreads) F.Errors.Fatal("that number of threads is unsupported");
                args.ThreadsAvailable = val;
                return;
            case SetClsw:
                var mr = new MatchResults();
                if (Regexp.Match(mr, arg, " *([A-Z0-9_]+) *= *(%c*?) *"))
                {
                    Globals.Create(Str.Duplicate(mr.Exp[0])!);
                    Globals.Set(Str.Duplicate(mr.Exp[0])!, Str.Duplicate(mr.Exp[1]));
                }
                else
                {
                    F.Errors.Fatal("following -set should be 'NAME = VALUE'");
                }
                return;
            case InternalClsw:
                args.InternalPath = Pathnames.FromText(arg);
                Globals.Set("internal", arg);
                return;
            case WorkspaceClsw:
                args.Workspace = Pathnames.FromText(arg);
                return;
            case ResultsClsw:
                args.ResultsFile = Filenames.FromText(arg);
                return;
        }
    }
}
