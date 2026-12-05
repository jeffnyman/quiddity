// Ported from inweb, literate module: Chapter 5/Patterns.w and Chapter 5/Format Methods.w
// (the parts the Inform tools can reach)
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>A weave pattern, as declared in WCL (upstream's <c>ls_pattern</c>).</summary>
public sealed class LsPattern
{
    public WclDeclaration? Declaration;

    /// <summary>Such as <c>HTML</c>.</summary>
    public TextStream? PatternName;

    /// <summary>The directory holding the pattern.</summary>
    public Pathname? PatternLocation;

    /// <summary>The pattern this one inherits from, if any.</summary>
    public TextStream? BasedOnName;

    /// <summary>The desired final format, such as <c>DVI</c>.</summary>
    public WeaveFormat? PatternFormat;

    public List<WeavePlugin> Plugins = [];
    public List<ColourScheme> ColourSchemes = [];

    /// <summary>A plugin name only.</summary>
    public TextStream? MathematicsPlugin;

    /// <summary>A plugin name only.</summary>
    public TextStream? FootnotesPlugin;

    /// <summary>A filename extension.</summary>
    public TextStream? InitialExtension;

    public List<TextStream> PostCommands = [];
    public List<TextStream> BlockedTemplates = [];
    public List<AssetRule> AssetRules = [];

    /// <summary>For example, <c>sections</c>.</summary>
    public TextStream? DefaultRange;

    public bool AssetsMode;
    public bool CommandsMode;
    public TextStream? Pending;
    public TextStream? PendingCommand;
    public int PendingLines;
}

/// <summary>
/// A format for woven output (upstream's <c>weave_format</c>). Formats are created only
/// by the weaver, which the Inform tools never run, so none exists in them.
/// </summary>
public sealed class WeaveFormat
{
    public TextStream FormatName = Str.New();
    public TextStream WovenExtension = Str.New();
}

/// <summary>The formats for woven output (upstream's <c>WeavingFormats::</c>).</summary>
public sealed class WeavingFormats
{
    /// <summary>Every format, in creation order; empty, since only the weaver creates formats.</summary>
    public List<WeaveFormat> All { get; } = [];

    public WeaveFormat? FindByName(TextStream? name)
    {
        foreach (var wf in All)
            if (Str.EqInsensitive(name, wf.FormatName))
                return wf;
        return null;
    }
}

/// <summary>
/// Weave patterns (upstream's <c>Patterns::</c>): reading their declarations, and the
/// queries the rest of the module makes of them.
/// </summary>
public sealed partial class Patterns
{
    private FoundationModule F => Literate.Foundation;

    /// <summary>Finds a pattern by name, as seen from a declaration, or halts.</summary>
    public LsPattern Find(WclDeclaration? d, TextStream? name)
    {
        var r = Literate.Wcl.ResolveResource(d, Wcl.PatternType, name);
        if (r is null)
        {
            F.WriteTo(F.StdOut, "\n");
            F.Errors.FatalWithText("could not find weave pattern '%S'", name);
        }
        return (LsPattern)r!.ObjectDeclared!;
    }

    partial void ParseDirectoryImpl(Pathname? p, ref WclDeclaration? result)
    {
        var m = Wcl.New(Wcl.MiscellanyType);
        m.AssociatedPath = p;
        foreach (var leafname in Directories.Listing(F, p))
        {
            if (Platform.IsFolderSeparator(Str.GetLastChar(leafname)))
            {
                var name = Str.New();
                F.WriteTo(name, "%S", leafname);
                Str.DeleteLastCharacter(name);
                var q = Pathnames.Down(p, name);
                var inner = Str.New();
                F.WriteTo(inner, "%S", leafname);
                Str.DeleteLastCharacter(inner);
                F.WriteTo(inner, ".inweb");
                var patternFile = Filenames.In(q, inner);
                if (TextFiles.Exists(F, patternFile) == false)
                {
                    // Upstream declares a second, inner variable here, so a pattern.inweb
                    // file found below is not the one read: the read is of the missing file.
                    var innerPatternFile = Filenames.In(q, Str.Literal("pattern.inweb"));
                    if (TextFiles.Exists(F, innerPatternFile) == false)
                    {
                        innerPatternFile = Filenames.In(q, Str.Literal("pattern.txt"));
                        if (TextFiles.Exists(F, innerPatternFile))
                            F.WriteTo(F.StdErr,
                                "Warning: pattern at %p out of date: still has a pattern.txt file\n", q);
                        continue;
                    }
                }
                var d = Literate.Wcl.ReadJustOne(patternFile, Wcl.PatternType);
                if (d is not null) Wcl.PlaceWithin(d, m);
            }
        }
        result = m;
    }

    partial void ParseDeclarationImpl(WclDeclaration d)
    {
        var wp = new LsPattern
        {
            Declaration = d,
            AssetRules = Literate.Assets.NewAssetRulesList(),
        };
        var tfp = d.BodyPosition.Clone();
        foreach (var l in d.DeclarationLines)
        {
            var line = Str.New();
            Str.Copy(line, l);
            ScanPatternLine(line, tfp, wp);
            tfp.LineCount++;
        }
        if (wp.AssetsMode)
            Wcl.Error(d, d.DeclarationPosition, "pattern definition ended with 'assets' open: missing 'end'?");
        if (wp.CommandsMode)
            Wcl.Error(d, d.DeclarationPosition, "pattern definition ended with 'commands' open: missing 'end'?");
        d.ObjectDeclared = wp;
        wp.PatternLocation = Filenames.Up(d.AssociatedFile);
        wp.PatternName = Str.Duplicate(d.Name);
        var name = Str.New();
        F.WriteTo(name, "%S", Pathnames.DirectoryName(wp.PatternLocation));
        if (Str.NeInsensitive(name, wp.PatternName))
        {
            var msg = Str.New();
            F.WriteTo(msg, "pattern has two different names, '%S' and '%S'", name, wp.PatternName);
            Wcl.Error(d, d.DeclarationPosition, msg);
        }
    }

    public bool HtmlBased(WclDeclaration? d, LsPattern? wp)
    {
        while (wp is not null)
        {
            if (Str.EqInsensitive(wp.PatternName, Str.Literal("HTML"))) return true;
            wp = Basis(d, wp);
        }
        return false;
    }

    partial void ResolveDeclarationImpl(WclDeclaration d)
    {
    }

    public TextStream? GetMathematicsPlugin(LsWeb w, LsPattern? wp)
    {
        if (wp is null) return null;
        if (Str.Len(wp.MathematicsPlugin) == 0)
        {
            var basis = Basis(w.Declaration, wp);
            if (basis is not null) return GetMathematicsPlugin(w, basis);
        }
        return wp.MathematicsPlugin;
    }

    public LsPattern? Basis(WclDeclaration? d, LsPattern? wp)
    {
        if (wp is not null && Str.Len(wp.BasedOnName) > 0)
            return Find(d, wp.BasedOnName);
        return null;
    }

    /// <summary>Reads one line of a pattern declaration.</summary>
    public void ScanPatternLine(TextStream line, TextFilePosition tfp, LsPattern wp)
    {
        Str.TrimWhiteSpace(line);
        if (Str.Len(line) == 0) return;

        var mr = new MatchResults();
        if (wp.PendingCommand is not null)
        {
            if (Str.EqInsensitive(line, Str.Literal("}")))
            {
                Literate.Assets.AddAssetRule(wp.AssetRules, wp.Pending, wp.PendingCommand, tfp);
                wp.PendingCommand = null;
            }
            else
            {
                if (wp.PendingLines++ > 0) F.WriteTo(wp.PendingCommand, "\n");
                F.WriteTo(wp.PendingCommand, "%S", line);
            }
        }
        else if (wp.AssetsMode)
        {
            if (Str.EqInsensitive(line, Str.Literal("end")))
            {
                wp.AssetsMode = false;
            }
            else
            {
                var mr2 = new MatchResults();
                if (Regexp.Match(mr2, line, "(%c+) (.%C+?) files"))
                {
                    Literate.Assets.AddAssetRule(wp.AssetRules, mr2.Exp[1], mr2.Exp[0], tfp);
                }
                else if (Regexp.Match(mr2, line, "for each (.%C+?) file (%c+) {"))
                {
                    wp.Pending = Str.Duplicate(mr2.Exp[0]);
                    wp.PendingCommand = Str.New();
                    if (Str.EqInsensitive(mr2.Exp[1], Str.Literal("prefix")))
                        F.WriteTo(wp.PendingCommand, "prefix = ");
                    if (Str.EqInsensitive(mr2.Exp[1], Str.Literal("suffix")))
                        F.WriteTo(wp.PendingCommand, "suffix = ");
                    if (Str.EqInsensitive(mr2.Exp[1], Str.Literal("embed")))
                        F.WriteTo(wp.PendingCommand, "prefix = ");
                    if (Str.Len(wp.PendingCommand) == 0)
                        F.Errors.InTextFile("action must be 'prefix', 'suffix' or 'embed'", tfp);
                    wp.PendingLines = 0;
                }
                else
                {
                    F.Errors.InTextFile("line in assets block not recognised", tfp);
                }
            }
        }
        else if (wp.CommandsMode)
        {
            if (Str.EqInsensitive(line, Str.Literal("end")))
                wp.CommandsMode = false;
            else
                wp.PostCommands.Add(Str.Duplicate(line));
        }
        else
        {
            if (Str.EqInsensitive(line, Str.Literal("assets")))
            {
                wp.AssetsMode = true;
            }
            else if (Str.EqInsensitive(line, Str.Literal("commands")))
            {
                wp.CommandsMode = true;
            }
            else if (Regexp.Match(mr, line, "(%c+) *: *(%c+?)"))
            {
                var key = mr.Exp[0];
                var value = Str.Duplicate(mr.Exp[1]);
                if (Str.EqInsensitive(key, Str.Literal("based on")))
                {
                    wp.BasedOnName = Str.Duplicate(value);
                }
                else if (Str.EqInsensitive(key, Str.Literal("plugin")))
                {
                    var name = PluginName(value, tfp);
                    if (Str.Len(name) > 0)
                        wp.Plugins.Add(Literate.Assets.New(name));
                }
                else if (Str.EqInsensitive(key, Str.Literal("format")))
                {
                    wp.PatternFormat = Literate.WeavingFormats.FindByName(value);
                }
                else if (Str.EqInsensitive(key, Str.Literal("default range")))
                {
                    wp.DefaultRange = Str.Duplicate(value);
                }
                else if (Str.EqInsensitive(key, Str.Literal("initial extension")))
                {
                    wp.InitialExtension = Str.Duplicate(value);
                }
                else if (Str.EqInsensitive(key, Str.Literal("mathematics plugin")))
                {
                    wp.MathematicsPlugin = PluginName(value, tfp);
                }
                else if (Str.EqInsensitive(key, Str.Literal("footnotes plugin")))
                {
                    wp.FootnotesPlugin = PluginName(value, tfp);
                }
                else if (Str.EqInsensitive(key, Str.Literal("block template")))
                {
                    wp.BlockedTemplates.Add(Str.Duplicate(value));
                }
                else
                {
                    F.Errors.InTextFile("unrecognised pattern command", tfp);
                }
            }
            else
            {
                F.Errors.InTextFile("unrecognised pattern command", tfp);
            }
        }
    }

    /// <summary>A plugin name, or null for <c>none</c> or (with an error) for a malformed name.</summary>
    public TextStream? PluginName(TextStream? arg, TextFilePosition? tfp)
    {
        var mr = new MatchResults();
        if (Regexp.Match(mr, arg, "(%i+)"))
        {
            if (Str.EqInsensitive(arg, Str.Literal("none"))) return null;
        }
        else
        {
            F.Errors.InTextFile("plugin names must be single alphanumeric words", tfp);
            arg = null;
        }
        return Str.Duplicate(arg);
    }

    /// <summary>Finds a file in a subdirectory of the pattern or the patterns it is based on.</summary>
    public Filename? FindFileInSubdirectory(LsWeb w, LsPattern? pattern, TextStream? dirname, TextStream? leafname)
    {
        for (var wp = pattern; wp is not null; wp = Basis(w.Declaration, wp))
        {
            var p = Pathnames.Down(wp.PatternLocation, dirname);
            var f = Filenames.In(p, leafname);
            if (TextFiles.Exists(F, f)) return f;
        }
        return null;
    }
}
