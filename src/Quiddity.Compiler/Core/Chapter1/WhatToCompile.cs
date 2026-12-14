// Ported from Inform 7, core module: Chapter 1/What To Compile.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Pb = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Core;

/// <summary>Upstream's <c>compile_task_data</c>.</summary>
public sealed class CompileTaskData : Allocated
{
    public BuildStep? Task;
    public InformProject? Project;
    public Pathname? Path;
    public Pathname? Materials;
    public Pathname? Build;
    public Filename? ExistingStoryfile;
    public int StageOfCompilation;
    public int NextResourceNumber;
}

public sealed partial class CoreModule
{
    public StopwatchTimer? Inform7Timer; // inform7_timer
    public StopwatchTimer? SupervisorTimer; // supervisor_timer
    public CompileTaskData? Inform7Task; // inform7_task
    public ParseNodeTree? LatestSyntaxTree; // latest_syntax_tree
    public int WriteEpsFormatMap; // write_EPS_format_map
    public int DoNotGenerateIndex; // do_not_generate_index
    public int DoNotGenerateProblems; // do_not_generate_problems
    public int DoNotUpdateExtensionsIndex; // do_not_update_extensions_index
    public int Inform7IndexRequirements; // inform7_index_requirements
}

public static partial class Task
{
    private const string Section = "Chapter 1/What To Compile.w";

    private static CompileTaskData CurrentTask(CompilerModule cm)
    {
        if (cm.Core.Inform7Task is null) InternalErrorException.Raise("there is no current task");
        return cm.Core.Inform7Task!;
    }

    public static void StartTimers(CompilerModule cm)
    {
        cm.Core.Inform7Timer = cm.Foundation.Time.StartStopwatch(null, Str.Literal("inform7 run"));
        // Under CORE_MODULE, pipelines are timed within the whole run.
        cm.Pipeline.OuterTimer = cm.Core.Inform7Timer;
        cm.Core.SupervisorTimer = cm.Foundation.Time.StartStopwatch(cm.Core.Inform7Timer, Str.Literal("supervisor"));
    }

    public static void StopTimers(CompilerModule cm) => cm.Foundation.Time.StopStopwatch(cm.Core.Inform7Timer!);

    public static void LogStopwatch(CompilerModule cm) =>
        Time.LogTiming(cm.Foundation, cm.Core.Inform7Timer, cm.Core.Inform7Timer!.TimeTaken);

    public static int CarryOut(CompilerModule cm, BuildStep? S)
    {
        var projectBundleExists = true;
        cm.Foundation.Time.StopStopwatch(cm.Core.SupervisorTimer!);
        var project = ProjectBundleManager.FromCopy(S!.AssociatedCopy);
        if (project is null)
        {
            project = ProjectFileManager.FromCopy(S.AssociatedCopy);
            projectBundleExists = false;
        }
        if (project is null) InternalErrorException.Raise("no project", "inform7/core-module/Chapter 1/What To Compile.w", 68);
        cm.Core.LatestSyntaxTree = project!.SyntaxTree;

        cm.Html.DocReferences.ReadXrefs();
        IssueProblemsArising(cm, project.AsCopy.Vertex);
        cm.Arch.Features.AllowActivationFunctions();
        cm.Arch.Features.RunActivationFunctions();

        if (cm.Foundation.Errors.ProblemCount > 0) return 0;

        if (cm.Core.Inform7Task is not null) InternalErrorException.Raise("cannot re-enter with new task", "inform7/core-module/Chapter 1/What To Compile.w", 78);
        var task = cm.Foundation.Memory.Create<CompileTaskData>();
        cm.Core.Inform7Task = task;
        task.Task = S;
        task.Project = project;
        task.Path = S.AssociatedCopy!.LocationIfPath;
        task.Build = Projects.BuildPath(project);
        task.Materials = Projects.MaterialsPath(project);
        task.ExistingStoryfile = null;
        task.StageOfCompilation = -1;
        task.NextResourceNumber = 3;

        DefaultLanguage.Set(cm.Inflections, Projects.GetLanguageOfSyntax(project));
        if (projectBundleExists) Gitignoring.Automatic(cm, project);

        return Sequence.CarryOut(cm, TargetVMs.DebugEnabled(task.Task.ForVM) ? 1 : 0);
    }

    public static Pathname? BuildFolder(CompilerModule cm)
    {
        var build = cm.Core.Inform7Task!.Build;
        if (build is not null)
            if (!Pathnames.CreateInFileSystem(cm.Foundation, build))
                return null;
        return build;
    }

    public static void IssueProblemsArising(CompilerModule cm, BuildVertex? V)
    {
        if (V!.Type == Graphs.CopyVertexType)
            SourceProblems.IssueProblemsArising(cm, V.AsCopy);
        foreach (var W in V.BuildEdges) IssueProblemsArising(cm, W);
        foreach (var W in V.UseEdges) IssueProblemsArising(cm, W);
    }

    private static readonly string[] Roman =
    [
        "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X",
        "XI", "XII", "XIII", "XIV", "XV", "XVI", "XVII", "XVIII", "XIX", "XX",
    ];

    public static void AdvanceStageTo(CompilerModule cm, int stage, TextStream? name, int X, int debugging, StopwatchTimer? timer)
    {
        var task = CurrentTask(cm);
        if (stage <= task.StageOfCompilation) InternalErrorException.Raise("not an advance", "inform7/core-module/Chapter 1/What To Compile.w", 132);
        if (stage >= 20) InternalErrorException.Raise("went too far", "inform7/core-module/Chapter 1/What To Compile.w", 133);
        if (task.StageOfCompilation >= 0 && cm.Foundation.Errors.ProblemCount == 0)
            PluginCalls.ProductionLine(cm, task.StageOfCompilation, debugging, timer);
        if (cm.Foundation.Errors.ProblemCount == 0)
        {
            cm.Foundation.DebuggingLog.NewPhase(Roman[stage], name);
            if (X >= 0) ProgressBar.Update(cm, X, 0);
        }
        task.StageOfCompilation = stage;
    }

    public static int IsBeforeStage(CompilerModule cm, int stage) => CurrentTask(cm).StageOfCompilation < stage ? 1 : 0;

    public static int IsDuringStage(CompilerModule cm, int stage) => CurrentTask(cm).StageOfCompilation == stage ? 1 : 0;

    public static int IsAfterStage(CompilerModule cm, int stage) => CurrentTask(cm).StageOfCompilation > stage ? 1 : 0;

    public static InformProject? Project(CompilerModule cm) => CurrentTask(cm).Project;

    public static TargetVM? Vm(CompilerModule cm) => CurrentTask(cm).Task!.ForVM;

    public static int VetoNumber(CompilerModule cm, int X)
    {
        if ((X > 32767 || X < -32768) && TargetVMs.Is16Bit(Vm(cm)))
        {
            StandardProblems.SentenceProblem(cm.Problems, SyntaxTree(cm), CoreSigil.P("PM_LiteralOverflow", Section, 177),
                "you use a number which is too large",
                "at least with the Settings for this project as they currently " +
                "are. (Change to Glulx to be allowed to use much larger numbers.)");
            return 1;
        }
        return 0;
    }

    public static InbuildEdition? Edition(CompilerModule cm) => CurrentTask(cm).Project!.AsCopy.Edition;

    public static ParseNodeTree? SyntaxTree(CompilerModule cm) => cm.Core.LatestSyntaxTree;

    public static InformLanguage? LanguageOfSyntax(CompilerModule cm) => Projects.GetLanguageOfSyntax(Project(cm));

    public static void AddKindInventions(CompilerModule cm) => StarTemplates.TranscribeAll(cm.Kinds, SyntaxTree(cm)!);

    public static void Verify(CompilerModule cm)
    {
        VerifyTree.VerifyIntegrity(SyntaxTree(cm)!);
        VerifyTree.VerifyStructure(SyntaxTree(cm)!);
    }

    public static void WarnAboutDeprecatedNests(CompilerModule cm)
    {
        var project = Project(cm)!;
        foreach (var ext in project.ExtensionsIncluded)
        {
            var N = Copies.Origin(ext.AsCopy);
            if (Nests.IsDeprecated(N))
            {
                var ename = Str.New();
                Copies.WriteCopy(ename, ext.AsCopy);
                Pb.QuoteStream(cm.Problems, 1, ename);
                StandardProblems.HandmadeWarning(cm.Problems, SyntaxTree(cm), CoreSigil.P("Untestable", Section, 221));
                Pb.IssueWarningSegment(cm.Problems,
                    "The extension '%1' was included from an external location, that is, " +
                    "from outside of this project's materials folder. That's allowed, and " +
                    "is how most authors managed things until 2023, but we now recommend " +
                    "moving all extensions needed for a project (other than those built " +
                    "into Inform itself) into the project's materials folder. " +
                    "If you do, this warning will go away.");
                Pb.IssueWarningEnd(cm.Problems);
            }
        }
    }

    public static int GetNextFreeBlorbResourceID(CompilerModule cm) => CurrentTask(cm).NextResourceNumber++;

    public static int RngSeed(CompilerModule cm) => CurrentTask(cm).Project!.FixRng;

    public static void MakeBuiltInKindConstructors(CompilerModule cm) =>
        Projects.LoadBuiltInKindConstructors(CurrentTask(cm).Project!);

    public static int BeginExecutionAtToBegin(CompilerModule cm) =>
        Projects.MainDefined(CurrentTask(cm).Project!) ? 0 : 1;

    public static Filename? UuidFile(CompilerModule cm) => Filenames.In(CurrentTask(cm).Path, Str.Literal("uuid.txt"));

    public static Filename? IfictionRecordFile(CompilerModule cm) =>
        Filenames.In(CurrentTask(cm).Path, Str.Literal("Metadata.iFiction"));

    public static Filename? LicensesFile(CompilerModule cm, int asHtml)
    {
        var task = CurrentTask(cm);
        if (asHtml != 0) return Filenames.In(task.Path, Str.Literal("Licenses.html"));
        return Filenames.In(task.Path, Str.Literal("Licenses.txt"));
    }

    public static Filename? ManifestFile(CompilerModule cm) => Filenames.In(CurrentTask(cm).Path, Str.Literal("manifest.plist"));

    public static Filename? BlurbFile(CompilerModule cm) => Filenames.In(CurrentTask(cm).Path, Str.Literal("Release.blurb"));

    public static Filename? CblorbReportFile(CompilerModule cm)
    {
        CurrentTask(cm);
        return Filenames.In(BuildFolder(cm), Str.Literal("StatusCblorb.html"));
    }

    public static Filename? ParseTreeFile(CompilerModule cm)
    {
        CurrentTask(cm);
        return Filenames.In(BuildFolder(cm), Str.Literal("Parse tree.txt"));
    }

    public static Filename? StoryfileFile(CompilerModule cm)
    {
        var V = CurrentTask(cm).Project!.UnblorbedVertex;
        if (V is null) return null;
        return V.AsFile;
    }

    public static Pathname? IndexPath(CompilerModule cm)
    {
        var P = Pathnames.Down(CurrentTask(cm).Path, Str.Literal("Index"));
        if (Pathnames.CreateInFileSystem(cm.Foundation, P)) return P;
        return null;
    }

    public static void WriteXMLHeadingsFile(CompilerModule cm)
    {
        if (!CurrentTask(cm).Project!.StandAlone)
            Headings.WriteAsXml(cm.Supervisor, SyntaxTree(cm)!, IndexLocations.XmlHeadingsFilename(cm.Index));
    }

    public static int WrapsExistingStoryfile(CompilerModule cm) => CurrentTask(cm).ExistingStoryfile is not null ? 1 : 0;

    public static void SetExistingStoryfile(CompilerModule cm, TextStream? name)
    {
        var task = CurrentTask(cm);
        if (name is null)
        {
            var leaf = Str.New();
            cm.Foundation.WriteTo(leaf, "story.%S", TargetVMs.GetUnblorbedExtension(Vm(cm)));
            task.ExistingStoryfile = Filenames.In(task.Materials, leaf);
        }
        else
        {
            task.ExistingStoryfile = Filenames.In(task.Materials, name);
        }
    }

    public static Filename? ExistingStoryfileFile(CompilerModule cm) => CurrentTask(cm).ExistingStoryfile;

    public static Filename? LargeCoverArtFile(CompilerModule cm, int JPEG)
    {
        var task = CurrentTask(cm);
        if (JPEG != 0) return Filenames.In(task.Materials, Str.Literal("Cover.jpg"));
        return Filenames.In(task.Materials, Str.Literal("Cover.png"));
    }

    public static Filename? EpsmapFile(CompilerModule cm) => Filenames.In(CurrentTask(cm).Materials, Str.Literal("Inform Map.eps"));

    public static Pathname? ResourcesPath(CompilerModule cm) => CurrentTask(cm).Materials;

    public static TextStream? FiguresDepartment(CompilerModule cm) => Str.Literal("Figures");

    public static TextStream? SoundsDepartment(CompilerModule cm) => Str.Literal("Sounds");

    public static TextStream? DataDepartment(CompilerModule cm) => Str.Literal("Data");

    public static Pathname? ReleasePath(CompilerModule cm) => Pathnames.Down(CurrentTask(cm).Materials, Str.Literal("Release"));

    public static Pathname? ReleasedFiguresPath(CompilerModule cm) => Pathnames.Down(ReleasePath(cm), Str.Literal("Figures"));

    public static Pathname? ReleasedSoundsPath(CompilerModule cm) => Pathnames.Down(ReleasePath(cm), Str.Literal("Sounds"));

    public static Pathname? ReleasedInterpreterPath(CompilerModule cm) =>
        Pathnames.Down(ReleasePath(cm), Str.Literal("interpreter"));

    public static void DisableOrEnableIndex(CompilerModule cm, int which) => cm.Core.DoNotGenerateIndex = which;

    public static void DisableOrEnableProblems(CompilerModule cm, int which) => cm.Core.DoNotGenerateProblems = which;

    public static void DisableOrEnableExtensionsUpdate(CompilerModule cm, int which) => cm.Core.DoNotUpdateExtensionsIndex = which;

    public static int ProblemsEnabled(CompilerModule cm) => cm.Core.DoNotGenerateProblems != 0 ? 0 : 1;

    public static void SpecifyIndexRequirements(CompilerModule cm)
    {
        cm.Core.Inform7IndexRequirements = 0;
        if (cm.Core.DoNotGenerateIndex == 0)
            cm.Core.Inform7IndexRequirements |= IndexStage.IndexRequiredBit;
        if (cm.Core.DoNotUpdateExtensionsIndex == 0)
            cm.Core.Inform7IndexRequirements |= IndexStage.ExtensionsIndexRequiredBit;
        if (cm.Core.WriteEpsFormatMap != 0)
            cm.Core.Inform7IndexRequirements |= IndexStage.EpsMapRequiredBit;
    }

    public static int GetIndexRequirements(CompilerModule cm) => cm.Core.Inform7IndexRequirements;
}
