// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Supervisor;

namespace Quiddity.InbuildTool;

/// <summary>
/// Making a new Inform project, as the Inform application does when asked for one: the
/// work of <c>inbuild -create</c>, which upstream does not have.
/// </summary>
public static class NewProjects
{
    /// <summary>
    /// Creates the project bundle <paramref name="P"/>, whose name must end <c>.inform</c>
    /// and which must not already exist: a <c>Source/story.ni</c> holding a title (from
    /// the bundle's name) and a room, and a <c>uuid.txt</c> holding a new IFID.
    /// </summary>
    public static void Create(SupervisorModule s, Pathname P)
    {
        var f = s.Foundation;
        var name = Pathnames.DirectoryName(P)?.ToString() ?? "";
        const string extension = ".inform";
        if (name.Length <= extension.Length || !name.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
        {
            f.Errors.WithText("a project's name must end '.inform', as in 'Hello.inform': '%S'", Pathnames.ToText(P));
            return;
        }
        var title = name[..^extension.Length];
        if (title.Contains('"'))
        {
            f.Errors.WithText("a project's name cannot contain a double quotation mark: '%S'", Pathnames.ToText(P));
            return;
        }
        if (Directory.Exists(s.Foundation.HostPath(P)) || File.Exists(s.Foundation.HostPath(P)))
        {
            f.Errors.WithText("there is already something at '%S'", Pathnames.ToText(P));
            return;
        }

        var source = Pathnames.Down(P, Str.Literal("Source"));
        Pathnames.CreateInFileSystemRecursively(s.Foundation, source);
        var story = Filenames.In(source, Str.Literal("story.ni"));
        File.WriteAllText(s.Foundation.HostPath(story), $"\"{title}\" by \"Anonymous\"\n\nThe Example Location is a room.\n");
        if (!ProjectBundleManager.WriteNewIfid(s, P)) f.Errors.WithText("could not write '%S/uuid.txt'", Pathnames.ToText(P));
        f.Print("Created the project '%S': its source text is in '%f'\n", Pathnames.ToText(P), story);
    }
}
