// Ported from intest: Chapter 2/Global Variables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Intest;

/// <summary>
/// The text variables held in common among all test cases (upstream's <c>Globals::</c>),
/// referred to in Delia code as <c>$$name</c>: set in recipe files with <c>-set</c>, at the
/// command line, and by intest itself (<c>platform</c>, <c>project</c>, <c>internal</c>,
/// <c>workspace</c> and <c>solutions</c>). Delia's local variables, <c>$NAME</c>, are
/// another matter.
/// </summary>
public sealed class Globals(IntestModule m)
{
    private readonly Dictionary<string, TextStream> dictionary = new(StringComparer.Ordinal);
    private readonly List<TextStream> created = [];

    /// <summary>Creates a variable, with an empty value, unless it already exists.</summary>
    public void Create(TextStream name)
    {
        if (dictionary.ContainsKey(name.ToString())) return;
        dictionary[name.ToString()] = Str.New();
        created.Add(name);
    }

    /// <summary>The variables' names, in the order they were created.</summary>
    public IReadOnlyList<TextStream> All => created;

    /// <summary>Whether a variable exists; the name may be written with or without its <c>$$</c>.</summary>
    public bool Exists(TextStream? name)
    {
        if (Str.Len(name) == 0) return false;
        var key = Str.New();
        if (Str.GetAt(name, 0) == '$' && Str.GetAt(name, 1) == '$') Str.Substr(key, Str.At(name, 2), Str.End(name));
        else Str.Copy(key, name);
        return dictionary.ContainsKey(key.ToString());
    }

    /// <summary>A variable's value, or null if there is no such variable.</summary>
    public TextStream? Get(TextStream? name)
    {
        if (Str.Len(name) == 0) return null;
        return dictionary.GetValueOrDefault(name!.ToString());
    }

    /// <summary>
    /// Sets a variable, which must exist, to a value in which each <c>$$varname</c> is
    /// replaced by the current value of that variable.
    /// </summary>
    public void Set(TextStream name, TextStream? original)
    {
        var value = Str.New();
        Str.Copy(value, original);
        var mr = new MatchResults();
        while (Regexp.Match(mr, value, "(%c*)$$(%i+)(%c*)"))
        {
            Str.Copy(value, mr.Exp[0]);
            if (dictionary.ContainsKey(mr.Exp[1]!.ToString()))
            {
                m.F.WriteTo(value, "%S", Get(mr.Exp[1]));
            }
            else
            {
                m.F.Errors.WithText("no such setting as $$%S", mr.Exp[1]);
                m.F.WriteTo(value, "(novalue)");
            }
            m.F.WriteTo(value, "%S", mr.Exp[2]);
        }
        if (!dictionary.TryGetValue(name.ToString(), out var stored))
            m.F.Errors.InternalError("can't find dictionary entry to write to");
        Str.Copy(stored, value);
    }

    public void Create(string name) => Create(Str.NewFromWideString(name));

    public void Set(string name, TextStream? value) => Set(Str.NewFromWideString(name), value);

    public TextStream? Get(string name) => Get(Str.NewFromWideString(name));

    /// <summary>A variable's value as a pathname, reading <c>/</c> as a folder separator on every platform.</summary>
    public Pathname? ToPathname(string name)
    {
        var text = Get(name);
        if (text is null) return null;
        return Pathnames.FromText(Separated(text));
    }

    /// <summary>A variable's value as a filename, or null if it is empty.</summary>
    public Filename? ToFilename(TextStream? name)
    {
        var text = Get(name);
        if (Str.Len(text) == 0) return null;
        return Filenames.FromText(Separated(text!));
    }

    public Filename? ToFilename(string name) => ToFilename(Str.NewFromWideString(name));

    private static TextStream Separated(TextStream text)
    {
        var val = Str.New();
        for (var i = 0; i < Str.Len(text); i++)
        {
            var c = Str.GetAt(text, i);
            Streams.PutC(Platform.IsFolderSeparator(c) ? '/' : c, val);
        }
        return val;
    }

    // ------------------------------------------------------------------------
    // Initialisation

    public void CreatePlatform(Pathname? home)
    {
        Create("platform");
        Set("platform", Str.NewFromWideString(m.F.PlatformName));
        var projectPath = Str.New();
        m.F.WriteTo(projectPath, "%p", home);
        Create("project");
        Set("project", projectPath);
    }

    public void CreateInternal()
    {
        Create("internal");
        Set("internal", Str.NewFromWideString("inform7/Internal"));
    }

    public void CreateWorkspace(Pathname? p, Pathname? internalPath)
    {
        Create("platform");
        Set("platform", Str.NewFromWideString(m.F.PlatformName));
        Create("workspace");
        Create("solutions");
        p ??= Pathnames.Down(m.Installation, Str.NewFromWideString("Workspace"));
        var pt = Str.New();
        m.F.WriteTo(pt, "%p", p);
        Set("workspace", pt);
        if (internalPath is null) Set("solutions", pt);
        if (internalPath is not null)
        {
            var solutions = Str.New();
            m.F.WriteTo(solutions, "%p", Pathnames.Down(internalPath, Str.NewFromWideString("Delia")));
            Set("solutions", solutions);
        }
    }

    public TextStream? GetPlatform() => Get("platform");
}
