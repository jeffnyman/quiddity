// Ported from inweb, literate module: Chapter 1/Bibliographic Data for Webs.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>A key-value pair of metadata about a web (upstream's <c>web_bibliographic_datum</c>).</summary>
public sealed class WebBibliographicDatum
{
    public TextStream Key = Str.New();
    public TextStream Value = Str.New();
    public bool DeclarationPermitted;
    public bool DeclarationMandatory;
    public bool OnOrOff;
    public bool DefaultSettingOnly;
    public WebBibliographicDatum? Alias;
}

/// <summary>Bibliographic data for webs (upstream's <c>Bibliographic::</c>).</summary>
public sealed class Bibliographic(LiterateModule lit)
{
    public static bool DatumCanBeDeclared(LsWeb w, TextStream? key)
    {
        var bd = LookUpDatum(w, key);
        if (bd is null) return false;
        while (bd.Alias is not null) bd = bd.Alias;
        return bd.DeclarationPermitted;
    }

    public static bool DatumOnOrOff(LsWeb w, TextStream? key)
    {
        var bd = LookUpDatum(w, key);
        if (bd is null) return false;
        while (bd.Alias is not null) bd = bd.Alias;
        return bd.OnOrOff;
    }

    public static void InitialiseData(LsWeb w)
    {
        SetDatum(w, Str.Literal("Title"), Str.Literal("Untitled"));
        SetDatum(w, Str.Literal("Author"), Str.Literal("Anonymous"));
        PresetDatum(w, Str.Literal("Purpose"), Str.Literal(""));
        SetDatum(w, Str.Literal("Language"), Str.Literal("None"));
        SetDatum(w, Str.Literal("Notation"), Str.Literal(""));

        var bd = SetDatum(w, Str.Literal("License"), null);
        bd.Alias = PresetDatum(w, Str.Literal("Licence"), null);

        PresetDatum(w, Str.Literal("Short Title"), null);
        PresetDatum(w, Str.Literal("Build Date"), null);
        PresetDatum(w, Str.Literal("Build Number"), null);
        PresetDatum(w, Str.Literal("Prerelease"), null);
        PresetDatum(w, Str.Literal("Semantic Version Number"), null);
        PresetDatum(w, Str.Literal("Version Number"), Str.Literal("1"));
        PresetDatum(w, Str.Literal("Version Name"), null);
        PresetDatum(w, Str.Literal("Preform Language"), null);
    }

    public void CheckRequiredData(LsWeb w)
    {
        foreach (var bd in w.BibliographicData)
            if (bd.DeclarationMandatory && (Str.Len(bd.Value) == 0))
                lit.Foundation.Errors.FatalWithText("The web does not specify '%S: ...'", bd.Key);
    }

    public static TextStream? GetDatum(LsWeb w, TextStream? key)
    {
        if (Str.BeginsWith(key, Str.Literal("Capitalized ")) || Str.BeginsWith(key, Str.Literal("Capitalised ")))
        {
            var key2 = Str.New();
            Str.Substr(key2, Str.At(key, 12), Str.End(key));
            var value2 = Str.Duplicate(GetDatum(w, key2));
            for (var i = 0; i < Str.Len(value2); i++)
                Str.PutAt(value2, i, Characters.ToUpper(Str.GetAt(value2, i)));
            return value2;
        }
        var bd = LookUpDatum(w, key);
        return bd?.Value;
    }

    public static bool DataExists(LsWeb w, TextStream? key)
    {
        var bd = LookUpDatum(w, key);
        return (bd is not null) && (Str.Len(bd.Value) > 0);
    }

    public static bool DatumHasBeenSet(LsWeb w, TextStream? key)
    {
        var bd = LookUpDatum(w, key);
        return (bd is not null) && (bd.DefaultSettingOnly == false);
    }

    public static WebBibliographicDatum? LookUpDatum(LsWeb w, TextStream? key)
    {
        foreach (var bd0 in w.BibliographicData)
            if (Str.Eq(key, bd0.Key))
            {
                var bd = bd0;
                while (bd.Alias is not null) bd = bd.Alias;
                return bd;
            }
        return null;
    }

    public static WebBibliographicDatum SetDatum(LsWeb w, TextStream? key, TextStream? val)
    {
        var bd = LookUpDatum(w, key);
        if (bd is null)
        {
            bd = new WebBibliographicDatum
            {
                Key = Str.Duplicate(key),
                Value = Str.Duplicate(val),
                DeclarationMandatory = false,
                DeclarationPermitted = true,
                OnOrOff = false,
                Alias = null,
                DefaultSettingOnly = false,
            };
            w.BibliographicData.Add(bd);
        }
        else
        {
            while (bd.Alias is not null) bd = bd.Alias;
            Str.Copy(bd.Value, val);
            bd.DefaultSettingOnly = false;
        }
        return bd;
    }

    public static WebBibliographicDatum PresetDatum(LsWeb w, TextStream? key, TextStream? val)
    {
        var bd = SetDatum(w, key, val);
        bd.DefaultSettingOnly = true;
        return bd;
    }

    /// <summary>
    /// Parses a <c>Key: Value</c> line, setting the datum if <paramref name="set"/>; returns
    /// whether the line had that form (and, unless <paramref name="throwError"/>, named a datum
    /// which can be declared).
    /// </summary>
    public bool ParseKvp(LsWeb w, TextStream? line, bool set, TextFilePosition tfp, TextStream? k, bool throwError)
    {
        var f = lit.Foundation;
        var rv = false;
        var mr = new MatchResults();
        if (Regexp.Match(mr, line, "([A-Z]%c+?): (%c+?) *"))
        {
            var key = Str.New();
            Str.Copy(key, mr.Exp[0]);
            var value = Str.New();
            Str.Copy(value, mr.Exp[1]);
            if (set)
            {
                if (DatumCanBeDeclared(w, key))
                {
                    if (DatumOnOrOff(w, key))
                    {
                        if (Str.NeWideString(value, "On") && Str.NeWideString(value, "Off"))
                        {
                            var err = Str.New();
                            f.WriteTo(err, "this setting must be 'On' or 'Off': %S", key);
                            f.Errors.InTextFileS(err, tfp);
                            Str.Clear(value);
                            f.WriteTo(value, "Off");
                        }
                    }
                    SetDatum(w, key, value);
                }
                else
                {
                    if (throwError)
                    {
                        var err = Str.New();
                        f.WriteTo(err, "no such bibliographic datum: %S", key);
                        f.Errors.InTextFileS(err, tfp);
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            if (k is not null)
            {
                Str.Clear(k);
                Str.Copy(k, key);
            }
            rv = true;
        }
        return rv;
    }
}
