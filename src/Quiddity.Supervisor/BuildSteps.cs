// Ported from Inform 7, inbuild/supervisor-module: Chapter 3/Build Steps.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Arch;
using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>Constructs a shell command to perform a skill (upstream's <c>BUILD_SKILL_COMMAND_MTID</c>).</summary>
public delegate bool BuildSkillCommand(BuildSkill S, BuildStep BS, TextStream command, BuildMethodology meth,
    List<InbuildNest>? search);

/// <summary>Performs a skill within the current executable (upstream's <c>BUILD_SKILL_INTERNAL_MTID</c>).</summary>
public delegate bool BuildSkillInternal(BuildSkill S, BuildStep BS, BuildMethodology meth, List<InbuildNest>? search);

/// <summary>
/// A skill (upstream's <c>build_skill</c>): an atomic task which the supervisor knows how
/// to perform, through a shell command, or internally, or both. A skill without one of
/// these methods cannot be performed that way.
/// </summary>
public sealed class BuildSkill
{
    public SupervisorModule Supervisor { get; internal set; } = null!;
    public TextStream Name { get; internal set; } = null!;
    public BuildSkillCommand? Command { get; set; }
    public BuildSkillInternal? Internal { get; set; }
}

/// <summary>
/// A build step (upstream's <c>build_step</c>): a skill with a docket of contextual data,
/// so that code outside the supervisor can carry it out without reaching into its state.
/// </summary>
public sealed class BuildStep
{
    public BuildSkill WhatToDo { get; internal set; } = null!;

    /// <summary>What to do it to.</summary>
    public BuildVertex Vertex { get; internal set; } = null!;

    public TargetVM? ForVM { get; internal set; }
    public InterArchitecture? ForArch { get; internal set; }
    public bool ForRelease { get; internal set; }

    /// <summary>For example, the Inform project causing this work.</summary>
    public InbuildCopy? AssociatedCopy { get; internal set; }
}

/// <summary>Build skills and steps (upstream's <c>BuildSteps::</c>).</summary>
public static class BuildSteps
{
    public static BuildSkill NewSkill(SupervisorModule s, TextStream? name) => new()
    {
        Supervisor = s,
        Name = Str.Duplicate(name),
    };

    /// <summary>Attaches a step to the script of a vertex.</summary>
    public static BuildStep Attach(BuildVertex vertex, BuildSkill toDo, bool rel, TargetVM? VM, InterArchitecture? arch,
        InbuildCopy? assoc)
    {
        var S = new BuildStep
        {
            WhatToDo = toDo,
            Vertex = vertex,
            ForVM = VM,
            ForArch = arch,
            ForRelease = rel,
            AssociatedCopy = assoc,
        };
        if (VM is not null && arch is null) S.ForArch = TargetVMs.GetArchitecture(VM);
        BuildScripts.AddStep(vertex.Script, S);
        return S;
    }

    /// <summary>
    /// Executes a step: works out a shell command, if the skill provides one, and prints
    /// or runs it; then performs the skill internally if the methodology calls for that.
    /// Inside <c>inform7</c> (with the core module), nothing is printed.
    /// </summary>
    public static bool Execute(BuildVertex V, BuildStep S, BuildMethodology BM, List<InbuildNest>? searchList)
    {
        var skill = S.WhatToDo;
        var s = skill.Supervisor;
        var rv = true;
        var command = Str.New();

        // Work out a shell command, and perhaps print or call it
        skill.Command?.Invoke(skill, S, command, BM, searchList);
        if (Str.Len(command) > 0) rv = Shell(s, command, BM);

        // Perform the skill internally if that's called for
        if (BM.Methodology == BuildMethodologies.InternalMethodology)
        {
            var returned = skill.Internal is not null && skill.Internal(skill, S, BM, searchList);
            if (!returned) rv = false;
        }

        if (!s.CoreModulePresent && !rv)
            s.Foundation.WriteTo(s.Foundation.StdErr, "Build failed at '%S'\n", command);
        return rv;
    }

    /// <summary>
    /// Prints a shell command (except inside <c>inform7</c>), and runs it if the
    /// methodology allows, returning whether it succeeded.
    /// </summary>
    public static bool Shell(SupervisorModule s, TextStream command, BuildMethodology BM)
    {
        var rv = true;
        var f = s.Foundation;
        if (!s.CoreModulePresent) f.WriteTo(f.StdOut, "%S\n", command);
        if (BM.Methodology == BuildMethodologies.ShellMethodology)
            rv = f.Shell.Run(command) == 0;
        return rv;
    }
}
