// Ported from Inform 7, core module: Chapter 1/What To Compile.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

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
    public static void StartTimers(CompilerModule cm) =>
        throw Seam.NotPorted("Task__start_timers");

    public static void StopTimers(CompilerModule cm) =>
        throw Seam.NotPorted("Task__stop_timers");

    public static void LogStopwatch(CompilerModule cm) =>
        throw Seam.NotPorted("Task__log_stopwatch");

    public static int CarryOut(CompilerModule cm, BuildStep? S) =>
        throw Seam.NotPorted("Task__carry_out");

    public static Pathname? BuildFolder(CompilerModule cm) =>
        throw Seam.NotPorted("Task__build_folder");

    public static void IssueProblemsArising(CompilerModule cm, BuildVertex? V) =>
        throw Seam.NotPorted("Task__issue_problems_arising");

    public static void AdvanceStageTo(CompilerModule cm, int stage, TextStream? name, int X, int debugging, StopwatchTimer? timer) =>
        throw Seam.NotPorted("Task__advance_stage_to");

    public static int IsBeforeStage(CompilerModule cm, int stage) =>
        throw Seam.NotPorted("Task__is_before_stage");

    public static int IsDuringStage(CompilerModule cm, int stage) =>
        throw Seam.NotPorted("Task__is_during_stage");

    public static int IsAfterStage(CompilerModule cm, int stage) =>
        throw Seam.NotPorted("Task__is_after_stage");

    public static InformProject? Project(CompilerModule cm) =>
        throw Seam.NotPorted("Task__project");

    public static TargetVM? Vm(CompilerModule cm) =>
        throw Seam.NotPorted("Task__vm");

    public static int VetoNumber(CompilerModule cm, int X) =>
        throw Seam.NotPorted("Task__veto_number");

    public static InbuildEdition? Edition(CompilerModule cm) =>
        throw Seam.NotPorted("Task__edition");

    public static ParseNodeTree? SyntaxTree(CompilerModule cm) =>
        throw Seam.NotPorted("Task__syntax_tree");

    public static InformLanguage? LanguageOfSyntax(CompilerModule cm) =>
        throw Seam.NotPorted("Task__language_of_syntax");

    public static void AddKindInventions(CompilerModule cm) =>
        throw Seam.NotPorted("Task__add_kind_inventions");

    public static void Verify(CompilerModule cm) =>
        throw Seam.NotPorted("Task__verify");

    public static void WarnAboutDeprecatedNests(CompilerModule cm) =>
        throw Seam.NotPorted("Task__warn_about_deprecated_nests");

    public static int GetNextFreeBlorbResourceID(CompilerModule cm) =>
        throw Seam.NotPorted("Task__get_next_free_blorb_resource_ID");

    public static int RngSeed(CompilerModule cm) =>
        throw Seam.NotPorted("Task__rng_seed");

    public static void MakeBuiltInKindConstructors(CompilerModule cm) =>
        throw Seam.NotPorted("Task__make_built_in_kind_constructors");

    public static int BeginExecutionAtToBegin(CompilerModule cm) =>
        throw Seam.NotPorted("Task__begin_execution_at_to_begin");

    public static Filename? UuidFile(CompilerModule cm) =>
        throw Seam.NotPorted("Task__uuid_file");

    public static Filename? IfictionRecordFile(CompilerModule cm) =>
        throw Seam.NotPorted("Task__ifiction_record_file");

    public static Filename? LicensesFile(CompilerModule cm, int asHtml) =>
        throw Seam.NotPorted("Task__licenses_file");

    public static Filename? ManifestFile(CompilerModule cm) =>
        throw Seam.NotPorted("Task__manifest_file");

    public static Filename? BlurbFile(CompilerModule cm) =>
        throw Seam.NotPorted("Task__blurb_file");

    public static Filename? CblorbReportFile(CompilerModule cm) =>
        throw Seam.NotPorted("Task__cblorb_report_file");

    public static Filename? ParseTreeFile(CompilerModule cm) =>
        throw Seam.NotPorted("Task__parse_tree_file");

    public static Filename? StoryfileFile(CompilerModule cm) =>
        throw Seam.NotPorted("Task__storyfile_file");

    public static Pathname? IndexPath(CompilerModule cm) =>
        throw Seam.NotPorted("Task__index_path");

    public static void WriteXMLHeadingsFile(CompilerModule cm) =>
        throw Seam.NotPorted("Task__write_XML_headings_file");

    public static int WrapsExistingStoryfile(CompilerModule cm) =>
        throw Seam.NotPorted("Task__wraps_existing_storyfile");

    public static void SetExistingStoryfile(CompilerModule cm, TextStream? name) =>
        throw Seam.NotPorted("Task__set_existing_storyfile");

    public static Filename? ExistingStoryfileFile(CompilerModule cm) =>
        throw Seam.NotPorted("Task__existing_storyfile_file");

    public static Filename? LargeCoverArtFile(CompilerModule cm, int JPEG) =>
        throw Seam.NotPorted("Task__large_cover_art_file");

    public static Filename? EpsmapFile(CompilerModule cm) =>
        throw Seam.NotPorted("Task__epsmap_file");

    public static Pathname? ResourcesPath(CompilerModule cm) =>
        throw Seam.NotPorted("Task__resources_path");

    public static TextStream? FiguresDepartment(CompilerModule cm) =>
        throw Seam.NotPorted("Task__figures_department");

    public static TextStream? SoundsDepartment(CompilerModule cm) =>
        throw Seam.NotPorted("Task__sounds_department");

    public static TextStream? DataDepartment(CompilerModule cm) =>
        throw Seam.NotPorted("Task__data_department");

    public static Pathname? ReleasePath(CompilerModule cm) =>
        throw Seam.NotPorted("Task__release_path");

    public static Pathname? ReleasedFiguresPath(CompilerModule cm) =>
        throw Seam.NotPorted("Task__released_figures_path");

    public static Pathname? ReleasedSoundsPath(CompilerModule cm) =>
        throw Seam.NotPorted("Task__released_sounds_path");

    public static Pathname? ReleasedInterpreterPath(CompilerModule cm) =>
        throw Seam.NotPorted("Task__released_interpreter_path");

    public static void DisableOrEnableIndex(CompilerModule cm, int which) =>
        throw Seam.NotPorted("Task__disable_or_enable_index");

    public static void DisableOrEnableProblems(CompilerModule cm, int which) =>
        throw Seam.NotPorted("Task__disable_or_enable_problems");

    public static void DisableOrEnableExtensionsUpdate(CompilerModule cm, int which) =>
        throw Seam.NotPorted("Task__disable_or_enable_extensions_update");

    public static int ProblemsEnabled(CompilerModule cm) =>
        throw Seam.NotPorted("Task__problems_enabled");

    public static void SpecifyIndexRequirements(CompilerModule cm) =>
        throw Seam.NotPorted("Task__specify_index_requirements");

    public static int GetIndexRequirements(CompilerModule cm) =>
        throw Seam.NotPorted("Task__get_index_requirements");
}
