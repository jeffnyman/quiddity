// Ported from Inform 7, main module: Chapter 1/Main.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Main;

public sealed partial class MainModule
{
    public const int InformTestingClsg = 5; // INFORM_TESTING_CLSG
    public const int CrashallClsw = 26; // CRASHALL_CLSW
    public const int DiagnosticsClsw = 27; // DIAGNOSTICS_CLSW
    public const int IndexClsw = 28; // INDEX_CLSW
    public const int ProblemsClsw = 29; // PROBLEMS_CLSW
    public const int CensusUpdateClsw = 30; // CENSUS_UPDATE_CLSW
    public const int ProgressClsw = 31; // PROGRESS_CLSW
    public const int RequireProblemClsw = 32; // REQUIRE_PROBLEM_CLSW
    public const int SigilsClsw = 33; // SIGILS_CLSW
    public const int TestOutputClsw = 34; // TEST_OUTPUT_CLSW
    public const int SilenceClsw = 35; // SILENCE_CLSW
    public const int CheckResourcesClsw = 36; // CHECK_RESOURCES_CLSW
    public const int InbuildVerboseClsw = 37; // INBUILD_VERBOSE_CLSW
    public const int InbuildVerbosityClsw = 38; // INBUILD_VERBOSITY_CLSW
    public const int LogToProjectClsw = 39; // LOG_TO_PROJECT_CLSW
    public const int NoDefinedClswValues = 40; // NO_DEFINED_CLSW_VALUES
    public const int NoDefinedClsgValues = 6; // NO_DEFINED_CLSG_VALUES

    public int SilenceIsGolden; // silence_is_golden
    public int IndexExplicitlySet; // index_explicitly_set
    public int ProblemsExplicitlySet; // problems_explicitly_set
    public Pathname? DiagnosticsPath; // diagnostics_path
    public TextStream? LogToProject; // log_to_project
}

public static partial class MainMain
{
    /// <summary>
    /// Upstream's <c>main</c>: here, as for the other tools, the run is made by the tool's
    /// entry point, which starts the foundation first; <paramref name="argv"/> excludes the
    /// program name.
    /// </summary>
    public static int Entry(CompilerModule cm, int argc, string[]? argv) => Deputy(cm, argc, argv);

    public static int Deputy(CompilerModule cm, int argc, string[]? argv)
    {
        var f = cm.Foundation;
        // Start up
        Startup.StartModules(cm);
        Task.StartTimers(cm);

        var proceed = ReadCommandLine(cm, argc, argv) != 0;
        f.SetPathToLPResources(Nests.GetLocation(Supervisor.Supervisor.InternalIfSet(cm.Supervisor)));
        PluginCalls.Start(cm);
        if (proceed)
        {
            if (cm.Main.SilenceIsGolden != 0)
                ProgressBar.EnableOrDisable(cm, 0);
            else
                f.Print("Inform 7 v10.2.0 has started.\n");
            InformProject? proj = null;
            // Find the project identified for us by Inbuild
            foreach (var P in f.Memory.LoopOver<InformProject>())
            {
                if (proj is not null) Quiddity.Problems.Problems.Fatal(cm.Problems, "Multiple projects given on the command line");
                proj = P;
            }
            if (proj is not null && proj.StandAlone)
            {
                if (cm.Main.IndexExplicitlySet == 0) Task.DisableOrEnableIndex(cm, 1);
                if (cm.Main.ProblemsExplicitlySet == 0) Task.DisableOrEnableProblems(cm, 1);
                ProgressBar.EnableOrDisable(cm, 0);
                if (f.DebuggingLog.DebugLogFilename is null)
                    f.DebuggingLog.SetAspectFromCommandLine(Str.Literal("nothing"), true);
            }
            if (cm.Main.SilenceIsGolden != 0) Task.DisableOrEnableProblems(cm, 1);

            // Open the debugging log and the problems report
            if ((proj is not null && !proj.StandAlone) || f.DebuggingLog.DebugLogFilename is not null)
            {
                if (proj is not null)
                {
                    var buildFolder = Projects.BuildPath(proj);
                    if (!Pathnames.CreateInFileSystem(cm.Foundation, buildFolder))
                        Quiddity.Problems.Problems.Fatal(cm.Problems,
                            "Unable to create Build folder for project: is it read-only?");
                    f.DebuggingLog.DebugLogFilename = Filenames.In(buildFolder, Str.Literal("Debug log.txt"));
                }
                f.DebuggingLog.Open();
                f.Log("inform7 was called as:");
                f.Log(" %s", "inform7");
                for (var i = 0; i < argc; i++) f.Log(" %s", argv![i]);
                f.Log("\n");
                f.CommandLine.PlayBackLog();
                if (Str.Len(cm.Main.LogToProject) > 0)
                    if (!f.DebuggingLog.SetAspectFromCommandLine(cm.Main.LogToProject, false))
                        Quiddity.Problems.Problems.Fatal(cm.Problems, "Unknown -log-to-project setting");
            }
            if (proj is not null)
            {
                if (Task.ProblemsEnabled(cm) != 0)
                {
                    var buildFolder = Projects.BuildPath(proj);
                    var PF = Filenames.In(buildFolder, Str.Literal("Problems.html"));
                    StandardProblems.StartProblemsReport(cm.Problems, PF);
                }
                else
                {
                    StandardProblems.StartProblemsReport(cm.Problems, null);
                }
                f.Html.SetLinkAbbreviationPath(Projects.Path(proj));
            }

            // Build the project
            Supervisor.Supervisor.GoOperational(cm.Supervisor);
            if (proj is not null)
            {
                InterSkill.EchoKitBuilding(cm.Supervisor);
                Copies.Build(f.StdOut, proj.AsCopy, BuildMethodologies.StayInCurrentProcess());
                Task.StopTimers(cm);
            }
        }

        // Post mortem logging
        if (f.Errors.ProblemCount == 0 && cm.Main.DiagnosticsPath is not null)
        {
            WriteDiagnostics(cm, Str.Literal("timings-diagnostics.txt"), Task.LogStopwatch);
            WriteDiagnostics(cm, Str.Literal("syntax-diagnostics.txt"), LogTaskSyntaxTree);
            WriteDiagnostics(cm, Str.Literal("syntax-summary.txt"), LogTaskSyntaxSummary);
            WriteDiagnostics(cm, Str.Literal("preform-diagnostics.txt"), c => c.Words.Instrumentation.Log());
            WriteDiagnostics(cm, Str.Literal("preform-summary.txt"), LogPreformSummary);
            WriteDiagnostics(cm, Str.Literal("verbs-diagnostics.txt"), c => VerbUsages.LogAll(c.Linguistics));
            WriteDiagnostics(cm, Str.Literal("excerpts-diagnostics.txt"), c => FromLexicon.Statistics(c.Lexicon));
            WriteDiagnostics(cm, Str.Literal("stock-diagnostics.txt"), c => Stock.LogAll(c.Linguistics));
        }
        if (proceed)
        {
            // Shutdown and rennab
            if (cm.Main.SilenceIsGolden == 0)
            {
                ProblemBuffer.WriteReports(cm.Problems, false);
                f.WriteTo(f.StdOut, "Inform 7 has finished.\n");
            }
        }
        if (f.Errors.ProblemCount > 0) ProblemSigils.Exit(cm.Problems, 1);
        // Shutting down the modules does nothing.
        return 0;
    }

    public static void WriteDiagnostics(CompilerModule cm, TextStream? leafname, Action<CompilerModule>? writeFn)
    {
        var f = cm.Foundation;
        var F = Filenames.In(cm.Main.DiagnosticsPath, leafname);
        var diagnosticsFile = Streams.OpenToFile(cm.Foundation, F, TextEncoding.IsoLatin1);
        if (diagnosticsFile is null) InternalErrorException.Raise("can't open diagnostics file", "inform7/Chapter 1/Main.w", 235);
        var saveDL = f.DebugLog;
        f.DebugLog = diagnosticsFile;
        Streams.EnableDebugging(f.DebugLog);
        writeFn!(cm);
        f.DebugLog = saveDL;
        Streams.Close(diagnosticsFile);
    }

    public static void LogTaskSyntaxTree(CompilerModule cm) =>
        Node.LogTree(cm.Syntax, cm.Foundation.DebugLog, Task.SyntaxTree(cm)!.RootNode);

    public static void LogPreformSummary(CompilerModule cm) =>
        cm.Words.Instrumentation.LogNt(cm.Values.Nonterminals.SLiteral, true);

    public static void LogTaskSyntaxSummary(CompilerModule cm) =>
        Node.SummariseTree(cm.Syntax, cm.Foundation.DebugLog, Task.SyntaxTree(cm)!.RootNode);

    public static int ReadCommandLine(CompilerModule cm, int argc, string[]? argv)
    {
        var f = cm.Foundation;
        var cl = f.CommandLine;
        cl.DeclareHeading("inform7: a compiler from source text to Inter code\n\nUsage: inform7 [OPTIONS]\n");

        // Register command-line arguments
        cl.BeginGroup(MainModule.InformTestingClsg, Str.Literal("for testing and debugging inform7"));
        cl.DeclareBooleanSwitch(MainModule.CrashallClsw, "crash-all", 1,
            "intentionally crash on Problem messages, for backtracing", false);
        cl.DeclareBooleanSwitch(MainModule.IndexClsw, "index", 1, "produce an Index", true);
        cl.DeclareBooleanSwitch(MainModule.ProblemsClsw, "problems", 1, "produce (an HTML) Problems report page", true);
        cl.DeclareBooleanSwitch(MainModule.CensusUpdateClsw, "census-update", 1,
            "withdrawn: previously, 'update the extensions census'", true);
        cl.DeclareBooleanSwitch(MainModule.ProgressClsw, "progress", 1, "display progress percentages", true);
        cl.DeclareBooleanSwitch(MainModule.SigilsClsw, "sigils", 1, "print Problem message sigils", false);
        cl.DeclareBooleanSwitch(MainModule.CheckResourcesClsw, "resource-checking", 1,
            "check that figures, sounds and similar resources exist at compile-time", true);
        cl.DeclareBooleanSwitch(MainModule.DiagnosticsClsw, "diagnostics", 2,
            "if no problems occur, write diagnostics files to directory X", false);
        cl.DeclareSwitch(MainModule.RequireProblemClsw, "require-problem", 2,
            "return 0 unless exactly this Problem message is generated");
        cl.DeclareSwitch(MainModule.LogToProjectClsw, "log-to-project", 2,
            "like -log X, but writing the debugging log into the project");
        cl.DeclareSwitch(MainModule.TestOutputClsw, "test-output", 2, "write output of internal tests to file X");
        cl.DeclareBooleanSwitch(MainModule.SilenceClsw, "silence", 1,
            "practice 'silence is golden': print only Unix-style errors", false);
        cl.DeclareBooleanSwitch(MainModule.InbuildVerboseClsw, "inbuild-verbose", 1, "equivalent to -inbuild-verbosity=1", false);
        cl.DeclareNumericalSwitch(MainModule.InbuildVerbosityClsw, "inbuild-verbosity", 1,
            "how much inbuild should explain: lowest is 0 (default), highest is 3");
        cl.EndGroup();
        Supervisor.Supervisor.DeclareOptions(cm.Supervisor);

        var sub = cl.Read(argv ?? [], (id, val, arg) => Switch(cm, id, val, arg, null),
            (id, opt) => Bareword(cm, id, opt, null));
        if (sub != CommandLine.NoClsub)
        {
            if (Supervisor.Supervisor.InternalIfSet(cm.Supervisor) is null)
            {
                var pathToInform = f.InstallationPath("INFORM7_PATH", Str.Literal("inform7"));
                Supervisor.Supervisor.AddNest(cm.Supervisor, Pathnames.Down(pathToInform, Str.Literal("Internal")),
                    Nests.InternalNestTag);
            }
            Supervisor.Supervisor.OptioneeringComplete(cm.Supervisor, null, true, L => CorePreform.Load(cm, L) != 0);
        }
        return sub != CommandLine.NoClsub ? 1 : 0;
    }

    public static void Switch(CompilerModule cm, int id, int val, TextStream? arg, object? state)
    {
        switch (id)
        {
            case MainModule.CrashallClsw:
                // Upstream also sets foundation's debugger_mode here.
                ProblemSigils.CrashOnProblems(cm.Problems, val != 0);
                break;
            case MainModule.IndexClsw:
                Task.DisableOrEnableIndex(cm, val != 0 ? 0 : 1);
                Task.DisableOrEnableExtensionsUpdate(cm, val != 0 ? 0 : 1);
                cm.Main.IndexExplicitlySet = 1;
                break;
            case MainModule.ProblemsClsw:
                Task.DisableOrEnableProblems(cm, val != 0 ? 0 : 1);
                cm.Main.ProblemsExplicitlySet = 1;
                break;
            case MainModule.CensusUpdateClsw:
                cm.Foundation.WriteTo(cm.Foundation.StdOut, "(ignoring -census-update and -no-census-update, " +
                    "which have been withdrawn)\n");
                break;
            case MainModule.ProgressClsw: ProgressBar.EnableOrDisable(cm, val); break;
            case MainModule.SigilsClsw: ProblemSigils.EchoSigils(cm.Problems, val != 0); break;
            case MainModule.RequireProblemClsw: ProblemSigils.Require(cm.Problems, arg); break;
            case MainModule.DiagnosticsClsw: cm.Main.DiagnosticsPath = Pathnames.FromText(arg); break;
            case MainModule.CheckResourcesClsw: ResourceFinder.SetMode(cm, val); break;
            case MainModule.TestOutputClsw: InternalTests.SetFile(cm, Filenames.FromText(arg)); break;
            case MainModule.LogToProjectClsw: cm.Main.LogToProject = Str.Duplicate(arg); break;
            case MainModule.SilenceClsw: cm.Main.SilenceIsGolden = 1; break;
            case MainModule.InbuildVerboseClsw: Supervisor.Supervisor.SetVerbosity(cm.Supervisor, 1); break;
            case MainModule.InbuildVerbosityClsw: Supervisor.Supervisor.SetVerbosity(cm.Supervisor, val); break;
        }
        Supervisor.Supervisor.Option(cm.Supervisor, id, val, arg);
    }

    public static void Bareword(CompilerModule cm, int id, TextStream? opt, object? state)
    {
        if (!Str.IsWhitespace(opt))
        {
            if (Platform.IsFolderSeparator(Str.GetLastChar(opt)))
                cm.Foundation.Errors.FatalWithText("to compile a project in a directory, use '-project %S'", opt);
            var F = Filenames.FromText(opt);
            if (!Supervisor.Supervisor.SetI7Source(cm.Supervisor, F))
                cm.Foundation.Errors.FatalWithText("unknown command line argument: %S (see -help)", opt);
        }
    }

    public static int SilenceIsGolden(CompilerModule cm) => cm.Main.SilenceIsGolden;
}
