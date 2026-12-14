// Ported from Inform 7, inbuild/supervisor-module: Chapter 3/Inblorb Skill.w,
// Chapter 3/Inform6 Skill.w, Chapter 3/Inform7 Skill.w and Chapter 3/Inter Skill.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Arch;
using Quiddity.Foundation;

namespace Quiddity.Supervisor;

public sealed partial class SupervisorModule
{
    public BuildSkill PackageUsingInblorbSkill { get; internal set; } = null!;
    public BuildSkill CompileUsingInform6Skill { get; internal set; } = null!;
    public BuildSkill CompileUsingInform7Skill { get; internal set; } = null!;
    public BuildSkill BuildKitUsingInterSkill { get; internal set; } = null!;
    public BuildSkill CodeGenerateUsingInterSkill { get; internal set; } = null!;

    /// <summary>Upstream's <c>echo_kit_building</c>.</summary>
    public bool EchoKitBuilding { get; internal set; }

    /// <summary>Upstream's <c>interskill_associated_project</c>.</summary>
    public InformProject? InterskillAssociatedProject { get; set; }

    /// <summary>Upstream's <c>interskill_debugging_flag</c>.</summary>
    public bool InterskillDebuggingFlag { get; internal set; }

    /// <summary>The quotation mark for filenames in shell commands: see <see cref="Foundation.Shell.CommandQuoteCharacter"/>.</summary>
    internal uint Quote => Foundation.Shell.CommandQuoteCharacter;
}

/// <summary>The skill of packaging a story file and associated resources into a blorb (upstream's <c>InblorbSkill::</c>).</summary>
public static class InblorbSkill
{
    public static void Create(SupervisorModule s)
    {
        s.PackageUsingInblorbSkill = BuildSteps.NewSkill(s, Str.Literal("package using inblorb"));
        s.PackageUsingInblorbSkill.Command = InblorbViaShell;
    }

    public static bool InblorbViaShell(BuildSkill skill, BuildStep S, TextStream command, BuildMethodology BM,
        List<InbuildNest>? searchList)
    {
        var s = skill.Supervisor;
        var project = Projects.FromCopy(S.AssociatedCopy);
        if (project is null) InternalErrorException.Raise("no project", "inbuild/supervisor-module/Chapter 3/Inblorb Skill.w", 18);

        Shell.QuoteFile(command, BM.ToInblorb, s.Quote);
        var blurb = Filenames.In(S.AssociatedCopy!.LocationIfPath, Str.Literal("Release.blurb"));
        Shell.QuoteFile(command, blurb, s.Quote);
        Shell.QuoteFile(command, S.Vertex.AsFile, s.Quote);
        return true;
    }
}

/// <summary>
/// The skill of compiling Inform 6 into a story file (upstream's <c>Inform6Skill::</c>),
/// which can only be performed through the shell.
/// </summary>
public static class Inform6Skill
{
    public static void Create(SupervisorModule s)
    {
        s.CompileUsingInform6Skill = BuildSteps.NewSkill(s, Str.Literal("compile using inform6"));
        s.CompileUsingInform6Skill.Command = Inform6ViaShell;
    }

    public static bool Inform6ViaShell(BuildSkill skill, BuildStep S, TextStream command, BuildMethodology BM,
        List<InbuildNest>? searchList)
    {
        var s = skill.Supervisor;
        var f = s.Foundation;
        Shell.QuoteFile(command, BM.ToInform6, s.Quote);

        var project = Projects.FromCopy(S.AssociatedCopy);
        if (project is null) InternalErrorException.Raise("no project", "inbuild/supervisor-module/Chapter 3/Inform6 Skill.w", 24);

        var build = Pathnames.Down(project!.AsCopy.LocationIfPath, Str.Literal("Build"));
        var infF = Filenames.In(build, Str.Literal("auto.inf"));

        f.WriteTo(command, "-kE2S");
        if (TargetVMs.DebugEnabled(S.ForVM)) f.WriteTo(command, "D");
        var ext = TargetVMs.GetUnblorbedExtension(S.ForVM);
        if (Str.Eq(ext, Str.Literal("ulx"))) ext = Str.Literal("G");
        // Quiddity: upstream writes the Z-machine's extension as it is ("z8"), which
        // Inform 6 reads as -z and an unknown -8; the switch for the version is -v8.
        else if (Str.Len(ext) == 2 && Str.GetAt(ext, 0) == 'z')
        {
            var version = Str.New();
            s.Foundation.WriteTo(version, "v%c", (int)Str.GetAt(ext, 1));
            ext = version;
        }
        f.WriteTo(command, "w%S ", ext);

        Shell.QuoteFile(command, infF, s.Quote);
        Shell.QuoteFile(command, S.Vertex.AsFile, s.Quote);
        return true;
    }
}

/// <summary>
/// The skill of turning source text into Inter (upstream's <c>Inform7Skill::</c>):
/// through a shell command to <c>inform7</c>, or, inside <c>inform7</c>, internally.
/// </summary>
public static class Inform7Skill
{
    public static void Create(SupervisorModule s)
    {
        s.CompileUsingInform7Skill = BuildSteps.NewSkill(s, Str.Literal("compile using inform7"));
        s.CompileUsingInform7Skill.Command = Inform7ViaShell;
        s.CompileUsingInform7Skill.Internal = Inform7Internally;
    }

    public static bool Inform7ViaShell(BuildSkill skill, BuildStep S, TextStream command, BuildMethodology BM,
        List<InbuildNest>? searchList)
    {
        var s = skill.Supervisor;
        var f = s.Foundation;
        var project = Projects.FromCopy(S.AssociatedCopy);
        if (project is null) InternalErrorException.Raise("no project", "inbuild/supervisor-module/Chapter 3/Inform7 Skill.w", 23);

        Shell.QuoteFile(command, BM.ToInform7, s.Quote);

        f.WriteTo(command, "-format=%S ", TargetVMs.GetFullFormatText(S.ForVM));

        foreach (var N in Projects.NestList(project!))
        {
            switch (Nests.GetTag(N))
            {
                case Nests.MaterialsNestTag: continue;
                case Nests.ExtensionNestTag: continue;
                case Nests.ExternalNestTag:
                    if (Nests.IsDeprecated(N)) f.WriteTo(command, "-deprecated-external ");
                    else f.WriteTo(command, "-external ");
                    break;
                case Nests.GenericNestTag: f.WriteTo(command, "-nest "); break;
                case Nests.InternalNestTag: f.WriteTo(command, "-internal "); break;
                default: InternalErrorException.Raise("mystery nest", "inbuild/supervisor-module/Chapter 3/Inform7 Skill.w", 41); break;
            }
            Shell.QuotePath(command, N.Location, s.Quote);
        }

        f.WriteTo(command, "-project ");
        Shell.QuotePath(command, S.AssociatedCopy!.LocationIfPath, s.Quote);
        return true;
    }

    /// <summary>
    /// Compiles internally, creating the Materials folder first if it doesn't exist, but
    /// only for projects in bundles. Without the core module, this fails.
    /// </summary>
    public static bool Inform7Internally(BuildSkill skill, BuildStep S, BuildMethodology BM,
        List<InbuildNest>? searchList)
    {
        var s = skill.Supervisor;
        var project = Projects.FromCopy(S.AssociatedCopy);
        if (project is null) InternalErrorException.Raise("no project", "inbuild/supervisor-module/Chapter 3/Inform7 Skill.w", 62);

        if (S.AssociatedCopy!.Edition.Work.Genre == s.ProjectBundleGenre)
            Pathnames.CreateInFileSystem(s.Foundation, Projects.MaterialsPath(project!));
        if (s.CarryOutTask is not null) return s.CarryOutTask(S);
        return false;
    }
}

/// <summary>
/// The skills of kit building and of code generation from Inter (upstream's
/// <c>InterSkill::</c>). Code generation can only be done internally, and only within
/// <c>inform7</c>, since the Inter it generates from is held in memory there.
/// </summary>
public static class InterSkill
{
    public static void Create(SupervisorModule s)
    {
        s.BuildKitUsingInterSkill = BuildSteps.NewSkill(s, Str.Literal("build kit using inter"));
        s.BuildKitUsingInterSkill.Command = BuildKitViaShell;
        s.BuildKitUsingInterSkill.Internal = BuildKitInternally;

        s.CodeGenerateUsingInterSkill = BuildSteps.NewSkill(s, Str.Literal("code generate using inter"));
        s.CodeGenerateUsingInterSkill.Internal = CodeGenerateInternally;
    }

    public static bool BuildKitViaShell(BuildSkill skill, BuildStep S, TextStream command, BuildMethodology BM,
        List<InbuildNest>? searchList)
    {
        var s = skill.Supervisor;
        var A = S.ForArch;
        if (A is null) InternalErrorException.Raise("no architecture given", "inbuild/supervisor-module/Chapter 3/Inter Skill.w", 34);
        var kitPath = S.AssociatedCopy!.LocationIfPath;
        Shell.QuoteFile(command, BM.ToInter, s.Quote);
        s.Foundation.WriteTo(command, "-architecture %S ", Architectures.ToCodename(A));
        s.Foundation.WriteTo(command, "-build-kit ");
        Shell.QuotePath(command, kitPath, s.Quote);
        return true;
    }

    public static void EchoKitBuilding(SupervisorModule s) => s.EchoKitBuilding = true;

    /// <summary>
    /// Builds a kit in the current process, which needs the pipeline module: see
    /// <see cref="SupervisorModule.BuildKitInternally"/>. Without it, this fails.
    /// </summary>
    public static bool BuildKitInternally(BuildSkill skill, BuildStep S, BuildMethodology BM,
        List<InbuildNest>? searchList)
    {
        var s = skill.Supervisor;
        if (s.BuildKitInternally is not null) return s.BuildKitInternally(S, BM, searchList);
        return false;
    }

    /// <summary>The <c>build-kit</c> pipeline, or any other pipeline, found by searching the nests.</summary>
    public static Filename? FilenameOfPipeline(SupervisorModule s, TextStream? name, List<InbuildNest> searchList)
    {
        var req = Requirements.AnyVersionOf(Works.New(s.PipelineGenre, name, null));
        var R = Nests.SearchForBest(s, req, searchList);
        if (R is null) return null;
        return R.Copy.LocationIfFile;
    }

    /// <summary>
    /// Generates code internally, which needs the pipeline and core modules: see
    /// <see cref="SupervisorModule.CodeGenerateInternally"/>. Without them, this fails.
    /// </summary>
    public static bool CodeGenerateInternally(BuildSkill skill, BuildStep S, BuildMethodology BM,
        List<InbuildNest>? searchList)
    {
        var s = skill.Supervisor;
        var project = Projects.FromCopy(S.AssociatedCopy);
        if (project is null) InternalErrorException.Raise("no project", "inbuild/supervisor-module/Chapter 3/Inter Skill.w", 137);
        if (s.CodeGenerateInternally is not null) return s.CodeGenerateInternally(S, BM, searchList);
        return false;
    }

    public static InformProject? GetAssociatedProject(SupervisorModule s) => s.InterskillAssociatedProject;

    public static void SetDebugging(SupervisorModule s) => s.InterskillDebuggingFlag = true;
}
