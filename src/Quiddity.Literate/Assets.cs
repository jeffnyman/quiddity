// Ported from inweb, literate module: Chapter 5/Assets, Plugins and Colour Schemes.w
// (the parts the Inform tools can reach)
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>A plugin which a weave can use (upstream's <c>weave_plugin</c>).</summary>
public sealed class WeavePlugin
{
    public TextStream PluginName = Str.New();
    public int LastIncludedInRound;
}

/// <summary>A colour scheme for syntax-coloured code (upstream's <c>colour_scheme</c>).</summary>
public sealed class ColourScheme
{
    public TextStream? SchemeName;
    public TextStream? Prefix;
    public Filename? At;
    public int LastIncludedInRound;
}

/// <summary>How a pattern treats asset files with a given extension (upstream's <c>asset_rule</c>).</summary>
public sealed class AssetRule
{
    public const int EmbedAssetMethod = 1;
    public const int CopyAssetMethod = 2;
    public const int PrivateCopyAssetMethod = 3;
    public const int CollateAssetMethod = 4;

    /// <summary>The extension the rule applies to, or empty for the default rule.</summary>
    public TextStream AppliesTo = Str.New();

    /// <summary>One of the <c>*AssetMethod</c> values.</summary>
    public int Method;

    public TextStream Pre = Str.New();
    public TextStream Post = Str.New();
    public bool TransformNames;
}

/// <summary>Plugins and asset rules (upstream's <c>Assets::</c>).</summary>
public sealed class Assets(LiterateModule lit)
{
    private FoundationModule F => lit.Foundation;

    /// <summary>Every plugin, in creation order.</summary>
    public List<WeavePlugin> Plugins { get; } = [];

    /// <summary>The plugin of this name, created if need be.</summary>
    public WeavePlugin New(TextStream? name)
    {
        foreach (var existing in Plugins)
            if (Str.EqInsensitive(existing.PluginName, name))
                return existing;
        var wp = new WeavePlugin { PluginName = Str.Duplicate(name), LastIncludedInRound = 0 };
        Plugins.Add(wp);
        return wp;
    }

    /// <summary>A new list of asset rules, holding the default rule (copy).</summary>
    public List<AssetRule> NewAssetRulesList()
    {
        var l = new List<AssetRule>();
        AddAssetRule(l, Str.Literal(""), Str.Literal("copy"), null);
        return l;
    }

    /// <summary>
    /// Adds a rule to the list. As upstream, a rule changed by <see cref="NewRule"/> because
    /// it already applies to the extension is added again, and so appears twice.
    /// </summary>
    public void AddAssetRule(List<AssetRule> l, TextStream? ext, TextStream? line, TextFilePosition? tfp) =>
        l.Add(NewRule(l, ext, line, tfp));

    /// <summary>
    /// Applies a rule's command to the rule in the list for the extension, if there is one;
    /// otherwise to a new rule (not added to the list), which is returned.
    /// </summary>
    public AssetRule NewRule(List<AssetRule>? l, TextStream? ext, TextStream? line, TextFilePosition? tfp)
    {
        if (l is not null)
            foreach (var existing in l)
                if (Str.EqInsensitive(existing.AppliesTo, ext))
                {
                    ApplyCommand(existing, line, tfp);
                    return existing;
                }
        var r = new AssetRule { AppliesTo = Str.Duplicate(ext) };
        SetDefaults(r);
        ApplyCommand(r, line, tfp);
        return r;
    }

    private static void SetDefaults(AssetRule r)
    {
        r.Method = AssetRule.CopyAssetMethod;
        r.Pre = Str.New();
        r.Post = Str.New();
        r.TransformNames = false;
    }

    private void ApplyCommand(AssetRule r, TextStream? line, TextFilePosition? tfp)
    {
        var cmd = line;
        TextStream? detail = null;
        var mr = new MatchResults();
        if (Regexp.Match(mr, line, "(%c+?) *= *(%c*)"))
        {
            cmd = mr.Exp[0];
            detail = mr.Exp[1];
        }
        if (Str.Eq(cmd, Str.Literal("copy")))
        {
            SetDefaults(r);
            r.Method = AssetRule.CopyAssetMethod;
        }
        else if (Str.Eq(cmd, Str.Literal("privately copy")))
        {
            SetDefaults(r);
            r.Method = AssetRule.PrivateCopyAssetMethod;
        }
        else if (Str.Eq(cmd, Str.Literal("embed")))
        {
            SetDefaults(r);
            r.Method = AssetRule.EmbedAssetMethod;
        }
        else if (Str.Eq(cmd, Str.Literal("collate")))
        {
            SetDefaults(r);
            r.Method = AssetRule.CollateAssetMethod;
        }
        else if (Str.Eq(cmd, Str.Literal("prefix")))
        {
            r.Pre = Str.Duplicate(detail);
        }
        else if (Str.Eq(cmd, Str.Literal("suffix")))
        {
            r.Post = Str.Duplicate(detail);
        }
        else if (Str.Eq(cmd, Str.Literal("transform names in")))
        {
            r.TransformNames = true;
        }
        else
        {
            F.Errors.InTextFile("no such asset command", tfp);
            F.WriteTo(F.StdErr, "command: %S\n", cmd);
        }
    }

    /// <summary>The rule for an asset file, from the pattern or the patterns it is based on.</summary>
    public AssetRule ApplicableRule(WclDeclaration? d, LsPattern pattern, Filename f)
    {
        var ext = Str.New();
        Filenames.WriteExtension(ext, f);
        for (var p = pattern; p is not null; p = lit.Patterns.Basis(d, p))
            foreach (var r in p.AssetRules)
                if (Str.EqInsensitive(r.AppliesTo, ext))
                    return r;
        foreach (var r in pattern.AssetRules)
            if (Str.EqInsensitive(r.AppliesTo, Str.Literal("")))
                return r;
        throw new InternalErrorException("no default asset rule");
    }
}
