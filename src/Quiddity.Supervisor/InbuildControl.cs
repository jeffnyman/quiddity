// Ported from Inform 7, inbuild/supervisor-module: Chapter 1/Inbuild Control.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Arch;
using Quiddity.Foundation;

namespace Quiddity.Supervisor;

public sealed partial class SupervisorModule
{
    /// <summary>Upstream's <c>supervisor_verbosity</c>.</summary>
    public int SupervisorVerbosity { get; internal set; }

    /// <summary>Upstream's <c>inbuild_phase</c>.</summary>
    public int InbuildPhase { get; internal set; } = Supervisor.StartupInbuildPhase;

    // The genres, made by the managers when the module starts
    public InbuildGenre ExtensionGenre { get; internal set; } = null!;
    public InbuildGenre ExtensionBundleGenre { get; internal set; } = null!;
    public InbuildGenre KitGenre { get; internal set; } = null!;
    public InbuildGenre LanguageGenre { get; internal set; } = null!;
    public InbuildGenre PipelineGenre { get; internal set; } = null!;
    public InbuildGenre ProjectBundleGenre { get; internal set; } = null!;
    public InbuildGenre ProjectFileGenre { get; internal set; } = null!;
    public InbuildGenre TemplateGenre { get; internal set; } = null!;

    // Settings made at the command line
    public Filename? InterPipelineFile { get; internal set; }
    public Filename? TranspiledOutputFile { get; internal set; }

    /// <summary>Upstream's <c>pipeline_vars</c>: null unless the pipeline module is part of the tool.</summary>
    public Dict? PipelineVars => pipelineVariablesIfPresent;

    private readonly Dict? pipelineVariablesIfPresent;

    /// <summary>Destined to be compiled with debug features.</summary>
    public bool ThisIsADebugCompile { get; internal set; }

    /// <summary>Omit sections of source text marked not for release.</summary>
    public bool ThisIsAReleaseCompile { get; internal set; }

    /// <summary>What story file we will eventually have.</summary>
    public TextStream? OutputFormat { get; internal set; }

    /// <summary>Automatically fix missing or damaged extension metadata.</summary>
    public bool RepairMode { get; set; }

    /// <summary>The seed value, or 0 if not seeded.</summary>
    public int RngSeedAtStartOfPlay { get; internal set; }

    /// <summary>Upstream's <c>inter_pipeline_name</c>.</summary>
    public TextStream? InterPipelineName { get; internal set; }

    internal bool DashInternalUsed;

    /// <summary>Upstream's <c>shared_preform_callback</c>.</summary>
    public Func<InformLanguage, bool>? SharedPreformCallback { get; internal set; }

    internal TargetVM? CurrentTargetVM;

    // The nest list
    internal List<InbuildNest>? UnsortedNestList;
    internal InbuildNest? SharedInternalNest;
    internal InbuildNest? SharedExternalNest;
    internal List<InbuildNest>? SharedNestList;
    internal Pathname? SupervisorToolsLocation;

    /// <summary>
    /// Quiddity's: whether a project bundle with source text but no <c>uuid.txt</c> is given
    /// one, with a new IFID, when it is claimed (see <see cref="ProjectBundleManager"/>),
    /// rather than being in error. The parent tool sets this when it is about to build.
    /// </summary>
    public bool CreateMissingIfid { get; set; }

    // The shared project
    internal Pathname? ProjectBundleRequest;
    internal Filename? ProjectFileRequest;
    internal InformProject? ChosenProject;

    /// <summary>The nests in declaration order (upstream's <c>unsorted_nest_list</c>), or null if none has been added.</summary>
    public IReadOnlyList<InbuildNest>? UnsortedNests => UnsortedNestList;
}

/// <summary>
/// Inbuild Control: how the parent tool communicates with the supervisor to get
/// everything set up correctly (upstream's <c>Supervisor::</c>). The supervisor runs
/// through a sequence of phases on its way to being fully operational.
/// </summary>
public static class Supervisor
{
    // Phases
    public const int StartupInbuildPhase = 1;
    public const int ConfigurationInbuildPhase = 2;
    public const int PretinkeringInbuildPhase = 3;
    public const int TinkeringInbuildPhase = 4;
    public const int NestedInbuildPhase = 5;
    public const int TargetedInbuildPhase = 6;
    public const int GraphConstructionInbuildPhase = 7;
    public const int OperationalInbuildPhase = 8;

    // Command-line switch groups and switches: these have the same numbers in inform7
    // and inbuild, which declare their own after them.
    public const int InbuildInformClsg = 2;
    public const int InbuildResourcesClsg = 3;
    public const int InbuildInterClsg = 4;

    public const int ProjectClsw = 7;
    public const int BasicClsw = 8;
    public const int DebugClsw = 9;
    public const int ReleaseClsw = 10;
    public const int FormatClsw = 11;
    public const int SourceClsw = 12;
    public const int OClsw = 13;
    public const int CensusClsw = 14;
    public const int RngClsw = 15;
    public const int CaseClsw = 16;
    public const int NestClsw = 17;
    public const int InternalClsw = 18;
    public const int ExternalClsw = 19;
    public const int DeprecatedExternalClsw = 20;
    public const int TransientClsw = 21;
    public const int KitClsw = 22;
    public const int PipelineClsw = 23;
    public const int PipelineFileClsw = 24;
    public const int PipelineVariableClsw = 25;

    /// <summary>The first switch number free for the parent tool's own switches.</summary>
    public const int NextFreeClsw = 26;

    /// <summary>The first switch-group number free for the parent tool's own groups.</summary>
    public const int NextFreeClsg = 5;

    // ------------------------------------------------------------------------
    // Verbosity

    public static void SetVerbosity(SupervisorModule s, int level)
    {
        if (level < 0) level = 0;
        if (level > 3) level = 3;
        s.SupervisorVerbosity = level;
        if (level > 0) s.Foundation.WriteTo(s.Foundation.StdOut, "(inbuild verbosity set to %d)\n", level);
    }

    // ------------------------------------------------------------------------
    // Phases

    internal static void RunOnlyInPhase(SupervisorModule s, int p)
    {
        if (s.InbuildPhase < p) InternalErrorException.Raise("too soon");
        if (s.InbuildPhase > p) InternalErrorException.Raise("too late");
    }

    internal static void RunOnlyFromPhase(SupervisorModule s, int p)
    {
        if (s.InbuildPhase < p) InternalErrorException.Raise("too soon");
    }

    internal static void RunOnlyBeforePhase(SupervisorModule s, int p)
    {
        if (s.InbuildPhase >= p) InternalErrorException.Raise("too late");
    }

    public static void EnterPhase(SupervisorModule s, int p)
    {
        s.Explain(2, "(Supervisor phase %d: %S -> %d: %S)\n",
            s.InbuildPhase, PhaseName(s.InbuildPhase), p, PhaseName(p));
        s.InbuildPhase = p;
    }

    public static TextStream PhaseName(int p) => p switch
    {
        StartupInbuildPhase => Str.Literal("startup"),
        ConfigurationInbuildPhase => Str.Literal("configuration"),
        PretinkeringInbuildPhase => Str.Literal("pretinkering"),
        TinkeringInbuildPhase => Str.Literal("tinkering"),
        NestedInbuildPhase => Str.Literal("nested"),
        TargetedInbuildPhase => Str.Literal("targeted"),
        GraphConstructionInbuildPhase => Str.Literal("graphing"),
        OperationalInbuildPhase => Str.Literal("operational"),
        _ => Str.Literal("<unknown phase>"),
    };

    // ------------------------------------------------------------------------
    // Startup phase

    internal static void Start(SupervisorModule s)
    {
        ExtensionManager.Start(s);
        ExtensionBundleManager.Start(s);
        KitManager.Start(s);
        LanguageManager.Start(s);
        PipelineManager.Start(s);
        ProjectBundleManager.Start(s);
        ProjectFileManager.Start(s);
        TemplateManager.Start(s);

        InterSkill.Create(s);
        Inform7Skill.Create(s);
        Inform6Skill.Create(s);
        InblorbSkill.Create(s);

        ControlStructures.CreateStandard(s);

        EnterPhase(s, ConfigurationInbuildPhase);
        SetDefaults(s);
    }

    // ------------------------------------------------------------------------
    // Configuration phase

    public static void DeclareOptions(SupervisorModule s)
    {
        RunOnlyInPhase(s, ConfigurationInbuildPhase);
        var cl = s.Foundation.CommandLine;

        // Declare Inform-related options
        cl.BeginGroup(InbuildInformClsg, Str.Literal("for translating Inform source text to Inter"));
        cl.DeclareSwitch(ProjectClsw, "project", 2, "work within the Inform project X");
        cl.DeclareSwitch(BasicClsw, "basic", 1, "use Basic Inform language");
        cl.DeclareBooleanSwitch(DebugClsw, "debug", 1, "compile with debugging features even on a Release", false);
        cl.DeclareBooleanSwitch(ReleaseClsw, "release", 1, "compile a version suitable for a Release build", false);
        cl.DeclareTextualSwitch(FormatClsw, "format", 1, "compile to the format X (default is Inform6/32)");
        cl.DeclareSwitch(SourceClsw, "source", 2, "use file X as the Inform source text");
        cl.DeclareSwitch(OClsw, "o", 2, "use file X as the compiled output (not for use with -project)");
        cl.DeclareBooleanSwitch(CensusClsw, "census", 1, "withdrawn: previously, 'perform an extensions census'", false);
        cl.DeclareBooleanSwitch(RngClsw, "rng", 1, "fix the random number generator of the story file (for testing)", false);
        cl.DeclareSwitch(CaseClsw, "case", 2, "make any source links refer to the source in extension example X");
        cl.EndGroup();

        // Declare resource-related options
        cl.BeginGroup(InbuildResourcesClsg, Str.Literal("for locating resources in the file system"));
        cl.DeclareSwitch(NestClsw, "nest", 2, "add the nest at pathname X to the search list");
        cl.DeclareSwitch(InternalClsw, "internal", 2, "use X as the location of built-in material such as the Standard Rules");
        cl.DeclareSwitch(ExternalClsw, "external", 2, "use X as the user's home for installed material such as extensions");
        cl.DeclareSwitch(DeprecatedExternalClsw, "deprecated-external", 2,
            "same as -external X, but issues warnings if the nest is actually used");
        cl.DeclareSwitch(TransientClsw, "transient", 2, "(an option now withdrawn)");
        cl.EndGroup();

        // Declare Inter-related options
        cl.BeginGroup(InbuildInterClsg, Str.Literal("for tweaking code generation from Inter"));
        cl.DeclareSwitch(KitClsw, "kit", 2, "(an option now withdrawn)");
        cl.DeclareSwitch(PipelineClsw, "pipeline", 2, "specify code-generation pipeline by name (default is \"compile\")");
        cl.DeclareSwitch(PipelineFileClsw, "pipeline-file", 2, "specify code-generation pipeline as file X");
        cl.DeclareSwitch(PipelineVariableClsw, "variable", 2, "set pipeline variable X (in form name=value)");
        cl.EndGroup();
    }

    public static void SetDefaults(SupervisorModule s)
    {
        RunOnlyInPhase(s, ConfigurationInbuildPhase);
        // The pipeline variables, when the pipeline module is present, were given to
        // the module's constructor.
        SetInterPipeline(s, Str.Literal("compile"));
    }

    /// <summary>
    /// Sets the name of the pipeline: this can be done by <c>inform7</c> long after the
    /// configuration phase, if it reads a sentence like <c>Use inter pipeline "special".</c>
    /// </summary>
    public static void SetInterPipeline(SupervisorModule s, TextStream? name)
    {
        if (s.InterPipelineName is null) s.InterPipelineName = Str.New();
        else Str.Clear(s.InterPipelineName);
        s.Foundation.WriteTo(s.InterPipelineName, "%S", name);
        s.Explain(1, "(inter pipeline name set to %S)\n", name);
    }

    /// <summary>
    /// Handles a command-line option which the parent tool does not recognise, and
    /// which is therefore one of the supervisor's.
    /// </summary>
    public static void Option(SupervisorModule s, int id, int val, TextStream? arg)
    {
        RunOnlyInPhase(s, ConfigurationInbuildPhase);
        var f = s.Foundation;
        switch (id)
        {
            case DebugClsw: s.ThisIsADebugCompile = val != 0; break;
            case FormatClsw: s.OutputFormat = Str.Duplicate(arg); break;
            case ReleaseClsw: s.ThisIsAReleaseCompile = val != 0; break;
            case NestClsw:
                AddNest(s, Pathnames.FromText(arg), Nests.GenericNestTag); break;
            case InternalClsw:
                s.DashInternalUsed = true;
                AddNest(s, Pathnames.FromText(arg), Nests.InternalNestTag); break;
            case ExternalClsw:
                AddNest(s, Pathnames.FromText(arg), Nests.ExternalNestTag); break;
            case DeprecatedExternalClsw:
                Nests.Deprecate(AddNest(s, Pathnames.FromText(arg), Nests.ExternalNestTag)); break;
            case TransientClsw:
                f.Errors.Fatal("the -transient option has been withdrawn");
                break;
            case BasicClsw: Projects.EnterForcibleBasicMode(s); break;
            case KitClsw:
                f.Errors.Fatal("the -kit option has been withdrawn");
                break;
            case ProjectClsw:
                {
                    var P = Pathnames.FromText(arg);
                    if (!SetI7Bundle(s, P))
                        f.Errors.FatalWithText("can't specify the project twice: '%S'", arg);
                    break;
                }
            case SourceClsw:
                {
                    var F = Filenames.FromText(arg);
                    if (!SetI7Source(s, F))
                        f.Errors.FatalWithText("can't specify the source file twice: '%S'", arg);
                    break;
                }
            case OClsw: s.TranspiledOutputFile = Filenames.FromText(arg); break;
            case CensusClsw:
                f.WriteTo(f.StdOut, "(ignoring -census and -no-census, which have been withdrawn)\n");
                break;
            case PipelineClsw: s.InterPipelineName = Str.Duplicate(arg); break;
            case PipelineFileClsw: s.InterPipelineFile = Filenames.FromText(arg); break;
            case PipelineVariableClsw: SetAPipelineVariable(s, arg); break;
            case RngClsw:
                // 16339 is a well-known prime number for use in 16-bit random number algorithms
                if (val != 0) s.RngSeedAtStartOfPlay = -16339;
                else s.RngSeedAtStartOfPlay = 0;
                break;
            case CaseClsw: s.Html.SourceLinks.SetCase(arg); break;
        }
    }

    private static void SetAPipelineVariable(SupervisorModule s, TextStream? arg)
    {
        var mr = new MatchResults();
        if (Regexp.Match(mr, arg, "(%c+)=(%c+)"))
        {
            if (Str.GetFirstChar(arg) != '*')
                s.Foundation.Errors.Fatal("-variable names must begin with '*'");
            else if (s.PipelineVars is not null)
                Str.Copy(Dictionaries.CreateText(s.PipelineVars, mr.Exp[0]), mr.Exp[1]);
        }
        else
        {
            s.Foundation.Errors.Fatal("-variable should take the form 'name=value'");
        }
    }

    public static bool DashInternalWasUsed(SupervisorModule s) => s.DashInternalUsed;

    // ------------------------------------------------------------------------
    // The Pretinkering, Tinkering, Nested and Projected phases

    /// <summary>
    /// Called by the parent when it has finished with the command line: the supervisor
    /// runs through the next few phases, ending in the Targeted phase. The parent sets
    /// <paramref name="compileOnly"/> if it wants only a basic, non-incremental
    /// compilation of any project, as <c>inform7</c> does.
    /// </summary>
    public static void OptioneeringComplete(SupervisorModule s, InbuildCopy? C, bool compileOnly,
        Func<InformLanguage, bool>? preformCallback)
    {
        RunOnlyInPhase(s, ConfigurationInbuildPhase);
        EnterPhase(s, PretinkeringInbuildPhase);
        s.SharedPreformCallback = preformCallback;

        // Find the virtual machine
        var ext = s.OutputFormat;
        var withDebugging = false;
        if (!s.ThisIsAReleaseCompile || s.ThisIsADebugCompile) withDebugging = true;
        if (Str.Len(ext) == 0) ext = Str.Literal("Inform6");
        var VM = s.Arch.TargetVMs.FindWithHint(ext, withDebugging);
        SetCurrentVM(s, VM);
        if (VM is null) s.Foundation.Errors.Fatal("unrecognised compilation format");

        MakeProjectFromCommandLine(s, C);

        EnterPhase(s, TinkeringInbuildPhase);
        SortNestList(s);

        EnterPhase(s, NestedInbuildPhase);
        foreach (var proj in s.Foundation.Memory.LoopOver<InformProject>())
            Projects.SetCompilationOptions(proj, s.ThisIsAReleaseCompile, compileOnly, s.RngSeedAtStartOfPlay);

        EnterPhase(s, TargetedInbuildPhase);
    }

    public static TargetVM? CurrentVM(SupervisorModule s)
    {
        RunOnlyFromPhase(s, TinkeringInbuildPhase);
        return s.CurrentTargetVM;
    }

    public static void SetCurrentVM(SupervisorModule s, TargetVM? VM)
    {
        RunOnlyInPhase(s, PretinkeringInbuildPhase);
        s.CurrentTargetVM = VM;
        // Upstream's SVEXPLAIN evaluates its arguments only at this verbosity: for a null
        // VM, that is what raises the internal error.
        if (s.SupervisorVerbosity >= 1)
            s.Explain(1, "(target VM set to %S)\n", TargetVMs.GetFullFormatText(VM));
    }

    // ------------------------------------------------------------------------
    // The Graph Construction and Operational phases

    public static void GoOperational(SupervisorModule s)
    {
        RunOnlyInPhase(s, TargetedInbuildPhase);
        EnterPhase(s, GraphConstructionInbuildPhase);
        Copies.GraphEverything(s);
        EnterPhase(s, OperationalInbuildPhase);
    }

    // ------------------------------------------------------------------------
    // The nest list

    public static InbuildNest AddNest(SupervisorModule s, Pathname? P, int tag)
    {
        RunOnlyBeforePhase(s, TinkeringInbuildPhase);
        s.UnsortedNestList ??= [];
        var N = Nests.New(P);
        Nests.SetTag(N, tag);
        var setShared = false;
        s.UnsortedNestList.Add(N);
        if (tag == Nests.ExternalNestTag && s.SharedExternalNest is null)
        {
            s.SharedExternalNest = N;
            setShared = true;
        }
        if (tag == Nests.InternalNestTag && s.SharedInternalNest is null)
        {
            s.SharedInternalNest = N;
            setShared = true;
        }
        if (tag == Nests.InternalNestTag) Nests.Protect(N);
        s.Explain(2, "(%S%S nest set at %p)\n",
            setShared ? Str.Literal("shared ") : Str.Literal(""), Nests.TagName(tag), P);
        return N;
    }

    public static void SortNestList(SupervisorModule s)
    {
        RunOnlyInPhase(s, TinkeringInbuildPhase);
        s.SharedNestList = [];
        var unsorted = s.UnsortedNestList ?? [];
        foreach (var tag in (ReadOnlySpan<int>)[Nests.MaterialsNestTag, Nests.ExternalNestTag, Nests.GenericNestTag, Nests.InternalNestTag])
            foreach (var N in unsorted)
                if (Nests.GetTag(N) == tag)
                    s.SharedNestList.Add(N);
        ReportNestList(s, 2, Str.Literal("unsorted"), unsorted);
        ReportNestList(s, 1, Str.Literal("shared"), s.SharedNestList);
        s.Explain(1, "(shared internal nest: %p)\n", Nests.GetLocation(s.SharedInternalNest));
        s.Explain(1, "(shared external nest: %p)\n", Nests.GetLocation(s.SharedExternalNest));
    }

    public static void ReportNestList(SupervisorModule s, int level, TextStream desc, List<InbuildNest> L)
    {
        s.Explain(level, "(%S nest list:", desc);
        if (L.Count == 0)
        {
            s.Explain(level, " empty)\n");
            return;
        }
        foreach (var N in L)
            s.Explain(level, "\n    %S %p", Nests.TagName(Nests.GetTag(N)), Nests.GetLocation(N));
        s.Explain(level, ")\n");
    }

    public static List<InbuildNest> SharedNestList(SupervisorModule s)
    {
        RunOnlyFromPhase(s, NestedInbuildPhase);
        if (s.SharedNestList is null) InternalErrorException.Raise("nest list never sorted", "inbuild/supervisor-module/Chapter 1/Inbuild Control.w", 512);
        return s.SharedNestList!;
    }

    public static InbuildNest? Internal(SupervisorModule s)
    {
        RunOnlyFromPhase(s, NestedInbuildPhase);
        return s.SharedInternalNest;
    }

    public static InbuildNest? InternalIfSet(SupervisorModule s) => s.SharedInternalNest;

    public static InbuildNest? External(SupervisorModule s)
    {
        RunOnlyFromPhase(s, NestedInbuildPhase);
        return s.SharedExternalNest;
    }

    public static void SetToolsLocation(SupervisorModule s, Pathname? P) => s.SupervisorToolsLocation = P;

    /// <summary>The default location for internal resources, if there is no better indication.</summary>
    public static Pathname DefaultInternalPath(SupervisorModule s)
    {
        // Quiddity: without -tools or inform7/Internal here, the copy installed beside the executable
        if (s.SupervisorToolsLocation is null && InstalledResources.Fallback(s.Foundation) is { } installed) return installed;
        var P = s.SupervisorToolsLocation;
        P = Pathnames.Down(P, Str.Literal("inform7"));
        P = Pathnames.Down(P, Str.Literal("Internal"));
        return P;
    }

    /// <summary>
    /// Where the html module finds CSS files and similar resources (upstream's
    /// <c>INSTALLED_FILES_HTML_CALLBACK</c>).
    /// </summary>
    public static Pathname? InstalledFiles(SupervisorModule s)
    {
        if (s.SharedInternalNest is not null) return s.SharedInternalNest.Location;
        return DefaultInternalPath(s);
    }

    // ------------------------------------------------------------------------
    // The shared project

    public static bool SetI7Source(SupervisorModule s, Filename? F)
    {
        RunOnlyFromPhase(s, ConfigurationInbuildPhase);
        if (s.ProjectFileRequest is not null) return false;
        s.ProjectFileRequest = F;
        s.Explain(1, "(set project source file to: %f)\n", s.ProjectFileRequest);
        return true;
    }

    /// <summary>
    /// Sets the project bundle, and reads any expert settings file in its Materials
    /// folder (<c>inform7-settings.txt</c> or <c>inbuild-settings.txt</c>, depending on
    /// the parent tool).
    /// </summary>
    public static bool SetI7Bundle(SupervisorModule s, Pathname? P)
    {
        RunOnlyFromPhase(s, ConfigurationInbuildPhase);
        if (s.ProjectBundleRequest is not null) return false;
        s.ProjectBundleRequest = P;
        s.Explain(1, "(set project bundle path to: %p)\n", s.ProjectBundleRequest);
        var materials = Projects.MaterialisePathname(s, Pathnames.Up(P), Pathnames.DirectoryName(P));
        var leaf = Str.New();
        s.Foundation.WriteTo(leaf, "%s-settings.txt", s.Foundation.ProgramName);
        var expertSettings = Filenames.In(materials, leaf);
        if (TextFiles.Exists(s.Foundation, expertSettings))
        {
            s.Explain(1, "(reading further command-line settings from: %f)\n", expertSettings);
            s.Foundation.CommandLine.AlsoReadFile(expertSettings);
        }
        else
        {
            s.Explain(2, "(no command-line settings file found at %f)\n", expertSettings);
        }
        return true;
    }

    /// <summary>
    /// Makes the project of this run: the copy <paramref name="C"/> which the parent has
    /// identified, if any, or else from <c>-project</c>, or else from <c>-source</c>;
    /// and in every case applies <c>-source</c> to the result.
    /// </summary>
    public static void MakeProjectFromCommandLine(SupervisorModule s, InbuildCopy? C)
    {
        RunOnlyInPhase(s, PretinkeringInbuildPhase);

        Filename? F = null; // result of -source at the command line
        Pathname? P = null; // result of -project at the command line
        if (s.ProjectBundleRequest is not null) P = s.ProjectBundleRequest;
        if (s.ProjectFileRequest is not null) F = s.ProjectFileRequest;
        if (C is not null)
        {
            if (C.LocationIfPath is not null)
                s.Explain(1, "(project identified by parent tool: %p)\n", C.LocationIfPath);
            else
                s.Explain(1, "(project identified by parent tool: %f)\n", C.LocationIfFile);
        }
        else if (P is not null)
        {
            s.Explain(1, "(project identified by -project: %p)\n", P);
            C = ProjectBundleManager.ClaimFolderAsCopy(s, P);
            if (C is null) s.Foundation.Errors.Fatal("No such Inform project directory");
        }
        else if (F is not null)
        {
            s.Explain(1, "(project identified by -source: %f)\n", F);
            C = ProjectFileManager.ClaimFileAsCopy(s, F);
            if (C is null) s.Foundation.Errors.Fatal("No such Inform source file");
        }
        else
        {
            s.Explain(1, "(no designated project)\n");
        }
        if (C is not null)
        {
            var proj = Projects.FromCopy(C);
            if (proj is null) InternalErrorException.Raise("chosen project is not a project", "inbuild/supervisor-module/Chapter 1/Inbuild Control.w", 645);
            if (F is not null)
            {
                Projects.SetPrimarySource(proj!, F);
                Projects.SetPrimaryOutput(proj!, s.TranspiledOutputFile);
                if (s.TranspiledOutputFile is not null)
                    s.Explain(1, "(transpiled output redirected to: %f)\n", s.TranspiledOutputFile);
            }
            s.ChosenProject = proj;
        }
    }

    public static InformProject? ProjectSetAtCommandLine(SupervisorModule s) => s.ChosenProject;
}
