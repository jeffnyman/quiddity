// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity;

/// <summary>The virtual machine a story is compiled for.</summary>
public enum StoryFormat
{
    /// <summary>Glulx (upstream's <c>-format=Inform6/32</c>): a <c>.ulx</c> story file, or <c>.gblorb</c> on release.</summary>
    Glulx,

    /// <summary>The Z-machine (upstream's <c>-format=Inform6/16</c>): a <c>.z8</c> story file, or <c>.zblorb</c> on release.</summary>
    ZMachine,
}

/// <summary>
/// How a <see cref="CompilationContext"/> compiles and builds stories. Every path may be
/// absolute, or relative to <see cref="WorkingDirectory"/>.
/// </summary>
public sealed record CompilationOptions
{
    /// <summary>
    /// Inform's built-in resources (upstream's <c>inform7/Internal</c>: Basic Inform, the
    /// Standard Rules, the kits and so on). By default, <c>Internal</c> in the directory of
    /// the running program, where building <c>quiddity-inbuild</c> installs a copy. The
    /// kits are compiled into it when first needed, so it must be writable.
    /// </summary>
    public string? InternalDirectory { get; init; }

    /// <summary>A nest of the author's own extensions (upstream's <c>-external</c>), if any.</summary>
    public string? ExternalDirectory { get; init; }

    /// <summary>
    /// A legacy extensions area, if any: the shared folder of extensions that Inform apps before
    /// 10.1 installed into, as upstream's <c>-deprecated-external</c>. Its extensions are found
    /// as an <see cref="ExternalDirectory"/>'s are, but upstream warns when one is used, since
    /// extensions now belong in a project's materials folder.
    /// </summary>
    public string? LegacyExtensionsDirectory { get; init; }

    /// <summary>
    /// The Inform 6 libraries Quiddity includes, for <see cref="CompilationContext.CheckInform6"/>
    /// and <see cref="CompilationContext.BuildInform6"/>: by default, those installed beside the
    /// running program (<see cref="Inform6Libraries.DefaultDirectory"/>). A program using one of
    /// them is given it, unless an <c>include_path</c> is given, by the caller or the program.
    /// </summary>
    public string? Inform6LibrariesDirectory { get; init; }

    /// <summary>
    /// The directory against which relative paths are resolved, and in which the tools run.
    /// By default, the process's current directory, read when a run begins. Runs with
    /// different working directories can be made at once.
    /// </summary>
    public string? WorkingDirectory { get; init; }

    /// <summary>The virtual machine to compile for: Glulx by default.</summary>
    public StoryFormat Format { get; init; } = StoryFormat.Glulx;

    /// <summary>
    /// Whether to compile for release (upstream's <c>-release</c>): without the testing
    /// commands, and, when building, as a Blorb with the project's release materials.
    /// </summary>
    public bool Release { get; init; }

    /// <summary>
    /// Whether <see cref="CompilationContext.Compile"/> writes the story's index (upstream's
    /// <c>-index</c>, the default), which the results then carry. Without it (upstream's
    /// <c>-no-index</c>) a compilation is quicker. A build always writes the index, as
    /// <c>inbuild</c> runs the compiler with it.
    /// </summary>
    public bool Index { get; init; } = true;

    /// <summary>Further command-line arguments for the compiler or <c>inbuild</c>, given before the project.</summary>
    public IReadOnlyList<string> AdditionalArguments { get; init; } = [];
}
