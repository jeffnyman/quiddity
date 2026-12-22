// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Command;

/// <summary>What a verb works on.</summary>
internal enum TargetKind
{
    /// <summary>An Inform 7 project: its <c>.inform</c> folder.</summary>
    Project,

    /// <summary>An Inform 6 program: its main source file.</summary>
    Program,

    /// <summary>A story file, or a Blorb.</summary>
    StoryFile,
}

/// <summary>What a verb works on, and its full path.</summary>
internal sealed record Target(TargetKind Kind, string Path)
{
    /// <summary>The project's name, less <c>.inform</c>, or the file's name.</summary>
    public string Name => Kind == TargetKind.Project
        ? System.IO.Path.GetFileNameWithoutExtension(System.IO.Path.TrimEndingDirectorySeparator(Path))
        : System.IO.Path.GetFileName(Path);

    private static readonly string[] StoryExtensions = [".ulx", ".gblorb", ".glb", ".z3", ".z5", ".z8", ".zblorb", ".zlb", ".blorb", ".blb"];

    /// <summary>Whether a path could be a target: something that exists, or is named as a project is.</summary>
    public static bool Looks(string path, string here) =>
        File.Exists(System.IO.Path.GetFullPath(path, here)) || Directory.Exists(System.IO.Path.GetFullPath(path, here)) ||
        path.TrimEnd('/', '\\').EndsWith(".inform", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// The target a verb was given, or, if none, the project the current folder is in or the
    /// only project in it.
    /// </summary>
    /// <param name="given">The target as given, if it was.</param>
    /// <param name="kinds">The kinds of target the verb works on.</param>
    /// <exception cref="UsageException">There's no such target, or it isn't one the verb works on, or none was given and none can be found.</exception>
    /// <param name="here">The folder the command is run in.</param>
    public static Target Resolve(string? given, string here, params TargetKind[] kinds)
    {
        var target = given is null ? Default(here) : Of(given, here);
        if (!kinds.Contains(target.Kind))
            throw new UsageException(target.Kind switch
            {
                TargetKind.Program => $"{target.Name} is an Inform 6 program, and this verb is for Inform 7 projects.",
                TargetKind.StoryFile => $"{target.Name} is a story file, and this verb is for projects" + (kinds.Contains(TargetKind.Program) ? " and programs." : "."),
                _ => $"{target.Name} is a project, and this verb isn't for projects.",
            });
        return target;
    }

    private static Target Of(string given, string here)
    {
        var full = System.IO.Path.GetFullPath(given, here);
        if (File.Exists(full))
        {
            var extension = System.IO.Path.GetExtension(full).ToLowerInvariant();
            if (extension is ".inf" or ".i6") return new Target(TargetKind.Program, full);
            if (StoryExtensions.Contains(extension)) return new Target(TargetKind.StoryFile, full);
            // A file of a project, its story.ni say
            if (ProjectAround(System.IO.Path.GetDirectoryName(full)!) is { } around) return new Target(TargetKind.Project, around);
            throw new UsageException($"{given} isn't a project, an Inform 6 program or a story file.");
        }
        if (Directory.Exists(full))
        {
            if (ProjectAround(full) is { } around) return new Target(TargetKind.Project, around);
            if (OnlyProjectIn(full, given) is { } only) return new Target(TargetKind.Project, only);
            throw new UsageException($"There's no Inform 7 project in {given}.");
        }
        throw new UsageException($"There's no {given}.");
    }

    private static Target Default(string here)
    {
        if (ProjectAround(here) is { } around) return new Target(TargetKind.Project, around);
        if (OnlyProjectIn(here, "this folder") is { } only) return new Target(TargetKind.Project, only);
        throw new UsageException("There's no Inform 7 project in this folder, so one must be given.");
    }

    /// <summary>The project a folder is, or is in, or is the materials folder of; null if none.</summary>
    private static string? ProjectAround(string folder)
    {
        for (var dir = new DirectoryInfo(folder); dir is not null; dir = dir.Parent)
        {
            if (dir.Name.EndsWith(".inform", StringComparison.OrdinalIgnoreCase)) return dir.FullName;
            if (dir.Name.EndsWith(".materials", StringComparison.OrdinalIgnoreCase))
            {
                var project = dir.FullName[..^".materials".Length] + ".inform";
                if (Directory.Exists(project)) return project;
            }
        }
        return null;
    }

    /// <summary>The only project in a folder; null if there's none; an error if there are several.</summary>
    private static string? OnlyProjectIn(string folder, string described)
    {
        var projects = Directory.GetDirectories(folder, "*.inform").Order(StringComparer.Ordinal).ToList();
        if (projects.Count > 1)
            throw new UsageException($"There are {projects.Count} projects in {described}, so one must be given: " +
                string.Join(", ", projects.Select(System.IO.Path.GetFileName)) + ".");
        return projects.Count == 1 ? projects[0] : null;
    }
}
