// Ported from Inform 7, inblorb: Chapter 3/Templates.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.InblorbTool;

/// <summary>Templates for websites and interpreters, and where to find them (upstream's <c>Templates::</c>).</summary>
public sealed partial class InblorbTool
{
    private sealed class TemplatePath
    {
        public Pathname? TemplateRepository;
    }

    private sealed class Template
    {
        public TextStream TemplateName = null!;
        public TemplatePath TemplateLocation = null!;
        public Pathname? TemplatePathname;
        public Filename? LatestUse;
    }

    private readonly List<TemplatePath> templatePaths = [];
    private readonly List<Template> templates = [];
    private int noTemplatePaths;
    private bool templateDoesntExist;

    /// <summary>The blurb command "template path": paths are searched in the order given.</summary>
    private void TemplatesNewPath(Pathname? P)
    {
        templatePaths.Add(new TemplatePath { TemplateRepository = P });
        if (verboseMode)
            f.Print("! Template search path %d: <%p>\n", ++noTemplatePaths, P);
    }

    /// <summary>
    /// The subdirectory of <paramref name="P"/> whose name matches <paramref name="name"/>
    /// case-insensitively, or null.
    /// </summary>
    private Pathname? BestPath(Pathname? P, TextStream? name)
    {
        var match = Str.New();
        f.WriteTo(match, "%S%c", name, (uint)Platform.FolderSeparator);
        var L = Directories.Listing(f, P);
        TextStream? found = null;
        foreach (var candidate in L)
            if (Str.EqInsensitive(candidate, match))
                found = candidate;
        if (found is not null)
        {
            Str.DeleteLastCharacter(found);
            return Pathnames.Down(P, found);
        }
        return null;
    }

    /// <summary>The template path holding the named template, if it has the given file.</summary>
    private TemplatePath? SeekFile(TextStream? name, TextStream leafname, out Pathname? at)
    {
        at = null;
        foreach (var tp in templatePaths)
        {
            var T = BestPath(tp.TemplateRepository, name);
            if (T is not null)
            {
                var possible = Filenames.In(T, leafname);
                if (TextFiles.Exists(f, possible))
                {
                    at = T;
                    return tp;
                }
            }
        }
        return null;
    }

    /// <summary>Finds a template by name, case-insensitively, caching the result.</summary>
    private Template? TemplatesFind(TextStream? name)
    {
        foreach (var known in templates)
            if (Str.EqInsensitive(name, known.TemplateName))
                return known;
        var tp = SeekFile(name, Str.Literal("index.html"), out var at)
            ?? SeekFile(name, Str.Literal("source.html"), out at)
            ?? SeekFile(name, Str.Literal("style.css"), out at)
            ?? SeekFile(name, Str.Literal("(extras).txt"), out at)
            ?? SeekFile(name, Str.Literal("(manifest).txt"), out at);
        if (tp is not null)
        {
            var t = new Template
            {
                TemplateName = Str.Duplicate(name),
                TemplateLocation = tp,
                TemplatePathname = at,
            };
            templates.Add(t);
            return t;
        }
        return null;
    }

    /// <summary>
    /// Finds a file in the named template, or else in "Standard"; the first time a template
    /// cannot be found at all, an error is reported.
    /// </summary>
    private Filename? FindFileInSpecificTemplate(TextStream? name, TextStream? needed)
    {
        Template? t = TemplatesFind(name), standard = TemplatesFind(Str.Literal("Standard"));
        if (t is null)
        {
            if (!templateDoesntExist)
            {
                BlorbErrorF1S(
                    "Websites and play-in-browser interpreter web pages are created "
                    + "using named templates. (Basic examples are built into the Inform "
                    + "application. You can also create your own, putting them in the "
                    + "'Templates' subfolder of the project's Materials folder.) Each "
                    + "template has a name. On this Release, I tried to use the "
                    + "'%S' template, but couldn't find a copy of it anywhere.", name);
            }
            templateDoesntExist = true;
        }
        var path = TrySingle(t, needed);
        if (path is null && standard is not null) path = TrySingle(standard, needed);
        return path;
    }

    private Filename? TrySingle(Template? t, TextStream? needed)
    {
        if (t is null) return null;
        t.LatestUse = Filenames.In(t.TemplatePathname, needed);
        if (verboseMode) f.Print("! Trying <%f>\n", t.LatestUse);
        if (TextFiles.Exists(f, t.LatestUse)) return t.LatestUse;
        return null;
    }
}
