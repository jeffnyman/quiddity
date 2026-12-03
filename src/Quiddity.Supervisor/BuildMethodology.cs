// Ported from Inform 7, inbuild/supervisor-module: Chapter 3/Build Methodology.w
// and Chapter 3/Build Scripts.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>
/// How to carry out build steps (upstream's <c>build_methodology</c>): as a dry run,
/// printing hypothetical shell commands; by issuing the shell commands; or by calling
/// functions within the current executable. For the first two, the locations of the
/// tools' executables.
/// </summary>
public sealed class BuildMethodology
{
    public Filename ToInter { get; internal set; } = null!;
    public Filename ToInform6 { get; internal set; } = null!;
    public Filename ToInform7 { get; internal set; } = null!;
    public Filename ToInblorb { get; internal set; } = null!;

    /// <summary>One of the <c>*Methodology</c> values in <see cref="BuildMethodologies"/>.</summary>
    public int Methodology { get; internal set; }
}

/// <summary>Bundles of settings about how to carry out build steps (upstream's <c>BuildMethodology::</c>).</summary>
public static class BuildMethodologies
{
    public const int DryRunMethodology = 1;
    public const int ShellMethodology = 2;
    public const int InternalMethodology = 3;

    /// <summary>
    /// If <paramref name="tangled"/>, the tools are expected at, for example,
    /// <c>tools_path/inform7/Tangled/inform7</c>; otherwise at <c>tools_path/inform7</c>.
    /// </summary>
    public static BuildMethodology New(Pathname? toolsPath, bool tangled, int meth) => new()
    {
        Methodology = meth,
        ToInter = Filenames.In(ToolPath(toolsPath, tangled, "inter"), Str.Literal("inter")),
        ToInform6 = Filenames.In(ToolPath(toolsPath, tangled, "inform6"), Str.Literal("inform6")),
        ToInform7 = Filenames.In(ToolPath(toolsPath, tangled, "inform7"), Str.Literal("inform7")),
        ToInblorb = Filenames.In(ToolPath(toolsPath, tangled, "inblorb"), Str.Literal("inblorb")),
    };

    private static Pathname? ToolPath(Pathname? toolsPath, bool tangled, string tool)
    {
        var P = toolsPath;
        if (tangled)
        {
            P = Pathnames.Down(P, Str.Literal(tool));
            P = Pathnames.Down(P, Str.Literal("Tangled"));
        }
        return P;
    }

    /// <summary>The internal methodology, which is all <c>inform7</c> ever uses.</summary>
    public static BuildMethodology StayInCurrentProcess() => New(null, false, InternalMethodology);
}

/// <summary>A list of build steps (upstream's <c>build_script</c>).</summary>
public sealed class BuildScript
{
    public List<BuildStep> Steps { get; } = [];
}

/// <summary>Scripts of build steps (upstream's <c>BuildScripts::</c>).</summary>
public static class BuildScripts
{
    public static BuildScript New() => new();

    public static void AddStep(BuildScript BS, BuildStep S) => BS.Steps.Add(S);

    public static int ScriptLength(BuildScript? BS) => BS?.Steps.Count ?? 0;

    /// <summary>
    /// Executes the steps in sequence, halting at the first which fails: returns false if
    /// one did. An empty script succeeds.
    /// </summary>
    public static bool Execute(BuildVertex V, BuildScript BS, BuildMethodology BM, List<InbuildNest>? searchList)
    {
        var rv = true;
        foreach (var S in BS.Steps)
            if (rv)
                rv = BuildSteps.Execute(V, S, BM, searchList);
        return rv;
    }
}
