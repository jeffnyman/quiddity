// Ported from inweb, literate module: Chapter 2/Holons.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>A holon, a named or nameless fragment of code (upstream's <c>ls_holon</c>).</summary>
public sealed class LsHolon
{
    public bool MainHolon;
    public bool Webwide;
    public bool TopLevel;
    public bool PlacedEarly;
    public bool PlacedVeryEarly;
    public bool PlacedLate;
    public bool PlacedVeryLate;
    public TextStream? HolonName;
    public MarkdownItem? HolonNameAsMarkdown;
    public List<HolonUsage> HolonUsages = [];
    public LsChunk CorrespondingChunk = null!;

    /// <summary>Upstream's <c>addendum</c>: <c>TRUE</c> (1), <c>FALSE</c> (0) or <c>NOT_APPLICABLE</c> (-1).</summary>
    public int Addendum;

    public LsHolon? AddendumTo;
    public List<LsHolon> Addenda = [];
    public bool FileForm;
    public TextStream? FilePath;
    public ProgrammingLanguage? HolonLanguage;
}

/// <summary>Upstream's <c>ls_holon_namespace</c>.</summary>
public sealed class LsHolonNamespace
{
    public LsWeb? OwningWeb;
    public LsUnit? Owner;
    public Dict Names = null!;
    public List<LsHolon> Holons = [];
    public Dict ExpansionNames = null!;
    public List<TextStream> UnabbreviatedNames = [];
    public bool ContainsMain;
}

/// <summary>Upstream's <c>holon_usage</c>.</summary>
public sealed class HolonUsage
{
    public LsParagraph UsedInParagraph = null!;
    public int Multiplicity;
}

/// <summary>Holons and their namespaces (upstream's <c>Holons::</c>).</summary>
public sealed class Holons(LiterateModule lit)
{
    private const int NotApplicable = -1;

    private FoundationModule F => lit.Foundation;

    public LsHolon New(LsWeb? w, LsChunk? chunk, TextStream? holonName, int addendum, bool fileForm,
        TextStream? filePath, LsHolonNamespace ns, int bitmap, LsNotation ntn, ProgrammingLanguage? pl)
    {
        if (chunk is null) throw new InternalErrorException("loose holon");
        if ((bitmap & LineClassifiers.TangledToHolonBit) != 0) fileForm = true;
        var holon = new LsHolon
        {
            MainHolon = false,
            TopLevel = true,
            Webwide = false,
            HolonName = null,
        };
        if (Str.Len(holonName) > 0)
        {
            if (fileForm == false) holon.TopLevel = false;
            holon.HolonName = Str.Duplicate(holonName);
        }
        holon.CorrespondingChunk = chunk;
        holon.CorrespondingChunk.CodeExcerpt = CodeExcerpts.New();
        holon.Addendum = addendum;
        holon.FileForm = fileForm;
        if (fileForm)
        {
            holon.FilePath = Str.Len(filePath) > 0 ? Str.Duplicate(filePath) : Str.Duplicate(holonName);
            var f = Filenames.In(null, holon.FilePath);
            holon.HolonLanguage = lit.Languages.GuessFromFilename(w, f, 1);
            holon.HolonLanguage ??= lit.Languages.Find(w, Str.Literal("None"));
        }

        if ((bitmap & LineClassifiers.WebwideHolonBit) != 0) holon.Webwide = true;
        if ((bitmap & LineClassifiers.VeryEarlyHolonBit) != 0) { holon.PlacedVeryEarly = true; holon.TopLevel = true; }
        if ((bitmap & LineClassifiers.EarlyHolonBit) != 0) { holon.PlacedEarly = true; holon.TopLevel = true; }
        if ((bitmap & LineClassifiers.LateHolonBit) != 0) { holon.PlacedLate = true; holon.TopLevel = true; }
        if ((bitmap & LineClassifiers.VeryLateHolonBit) != 0) { holon.PlacedVeryLate = true; holon.TopLevel = true; }

        lit.LiterateSource.ProcessChunk(chunk, ntn.CodePreprocessor);
        lit.CodeExcerpts.Parse(ns, holon.CorrespondingChunk.CodeExcerpt,
            holon.CorrespondingChunk.FirstLine, null, ntn, pl);
        DeclareInNamespace(holon, ns);
        return holon;
    }

    public static LsHolonNamespace NewNamespace(LsWeb? w, LsUnit? owner)
    {
        if ((w is null) && (owner is null)) throw new InternalErrorException("lost holon namespace");
        return new LsHolonNamespace
        {
            OwningWeb = w,
            Owner = owner,
            Names = Dictionaries.New(128, false),
            ExpansionNames = Dictionaries.New(128, false),
            ContainsMain = false,
        };
    }

    public static LsHolonNamespace? Superior(LsHolonNamespace ns)
    {
        if (ns.Owner is null) return null;
        return ns.OwningWeb?.GlobalHolonNamespace;
    }

    private void DeclareInNamespace(LsHolon holon, LsHolonNamespace ns)
    {
        var un = UnabbreviateName(holon.HolonName, ns, out var mc);
        if (mc == 0)
        {
            var message = Str.New();
            F.WriteTo(message, "holon name '%S' looks like an abbreviation, but matches nothing previous", holon.HolonName);
            lit.WebErrors.RecordAt(message, holon.CorrespondingChunk.OnsetLine);
            return;
        }
        if (mc > 1)
        {
            var message = Str.New();
            F.WriteTo(message, "holon name '%S' looks like an abbreviation, but matches %d different previous names",
                holon.HolonName, mc);
            lit.WebErrors.RecordAt(message, holon.CorrespondingChunk.OnsetLine);
            return;
        }
        if (un != holon.HolonName) holon.HolonName = Str.Duplicate(un);

        var gns = Superior(ns);
        if (Str.Len(holon.HolonName) > 0)
        {
            if (Str.EqInsensitive(holon.HolonName, Str.Literal("Main")) && (holon.Addendum == 0))
            {
                if ((ns.Holons.Count > 0) || ((gns is not null) && (gns.Holons.Count > 0)))
                {
                    lit.WebErrors.RecordAt(
                        Str.Literal("if the holon name 'Main' is used at all, it must be first in the web"),
                        holon.CorrespondingChunk.FirstLine);
                }
                else
                {
                    holon.MainHolon = true;
                    holon.TopLevel = true;
                    holon.Webwide = true;
                }
            }

            var err = Str.New();
            var existing = FindHolon(holon.HolonName, ns, holon.Addendum == 1, err);
            if (existing is not null)
            {
                if (holon.Addendum == NotApplicable) holon.Addendum = 1;
                if (holon.Addendum != 0)
                {
                    holon.AddendumTo = existing;
                    holon.FileForm = existing.FileForm;
                    existing.Addenda.Add(holon);
                    AddToNamespace(holon, ns);
                    if ((gns is not null) && holon.Webwide) AddToNamespace(holon, gns);
                }
                else
                {
                    var message = Str.New();
                    F.WriteTo(message, "duplicate holon name '%S'", holon.HolonName);
                    lit.WebErrors.RecordAt(message, holon.CorrespondingChunk.OnsetLine);
                }
            }
            else
            {
                if (holon.Addendum == NotApplicable) holon.Addendum = 0;
                if (Str.Len(err) > 0)
                {
                    lit.WebErrors.RecordAt(err, holon.CorrespondingChunk.FirstLine);
                }
                else if (holon.Addendum == 1)
                {
                    var message = Str.New();
                    F.WriteTo(message, "holon says it is an addendum to '%S', but that has not been defined yet",
                        holon.HolonName);
                    lit.WebErrors.RecordAt(message, holon.CorrespondingChunk.OnsetLine);
                }
                else
                {
                    AddToNamespace(holon, ns);
                    if ((gns is not null) && holon.Webwide) AddToNamespace(holon, gns);
                }
            }
        }
        else
        {
            if (ns.ContainsMain || ((gns is not null) && gns.ContainsMain))
            {
                lit.WebErrors.RecordAt(
                    Str.Literal("because the first holon is called 'Main', all code has to be in named holons"),
                    holon.CorrespondingChunk.OnsetLine);
            }
            else
            {
                AddToNamespace(holon, ns);
                if ((gns is not null) && holon.Webwide) AddToNamespace(holon, gns);
            }
        }
    }

    private static void AddToNamespace(LsHolon holon, LsHolonNamespace ns)
    {
        if ((Str.Len(holon.HolonName) > 0) && (holon.Addendum == 0))
        {
            if (holon.MainHolon) ns.ContainsMain = true;
            Dictionaries.Create(ns.Names, holon.HolonName);
            Dictionaries.WriteValue(ns.Names, holon.HolonName, holon);
            AddUnToNamespace(holon.HolonName, holon, ns);
        }
        ns.Holons.Add(holon);
    }

    public static bool Abbreviated(TextStream? name) => Str.EndsWith(name, Str.Literal("..."));

    public static void SanitiseName(TextStream output, TextStream? name)
    {
        var i = 0;
        while ((i < Str.Len(name)) && Characters.IsWhitespace(Str.GetAt(name, i))) i++;
        while (i < Str.Len(name))
        {
            if (Characters.IsWhitespace(Str.GetAt(name, i)))
            {
                while ((i + 1 < Str.Len(name)) && Characters.IsWhitespace(Str.GetAt(name, i + 1))) i++;
                if (i + 1 < Str.Len(name)) Streams.PutC(' ', output);
            }
            else
            {
                Streams.PutC(Str.GetAt(name, i), output);
            }
            i++;
        }
    }

    public static void AddUnToNamespace(TextStream? name, LsHolon? from, LsHolonNamespace ns)
    {
        var de = Dictionaries.Find(ns.ExpansionNames, name);
        if (de is null)
        {
            Dictionaries.Create(ns.ExpansionNames, name);
            Dictionaries.WriteValue(ns.ExpansionNames, name, from);
            ns.UnabbreviatedNames.Add(Str.Duplicate(name));
        }
    }

    public static TextStream? UnabbreviateName(TextStream? name, LsHolonNamespace ns, out int mc)
    {
        if (Abbreviated(name))
        {
            int n = Str.Len(name) - 3, matches = 0;
            TextStream? match = null;
            foreach (var un in ns.UnabbreviatedNames)
            {
                var failed = false;
                for (var i = 0; i < n; i++)
                    if (Str.GetAt(name, i) != Str.GetAt(un, i))
                    {
                        failed = true;
                        break;
                    }
                if (failed == false)
                {
                    match = un;
                    matches++;
                }
            }
            mc = matches;
            return matches == 1 ? match : null;
        }
        mc = 1;
        return name;
    }

    public LsHolon? FindHolon(TextStream? name, LsHolonNamespace? ns, bool allowGlobals, TextStream? err)
    {
        while (ns is not null)
        {
            if (Str.Len(name) > 0)
            {
                if (Abbreviated(name))
                {
                    if ((ns.OwningWeb is not null) &&
                        (Conventions.GetInt(ns.OwningWeb, Conventions.HolonsCanBeAbbreviated) == Conventions.NoAbbrev))
                    {
                        F.WriteTo(err, "'%S' can't be used, because 'holons cannot be abbreviated' is in force", name);
                        return null;
                    }
                }
                var searchName = UnabbreviateName(name, ns, out var mc);
                if (mc > 1)
                {
                    foreach (var un in ns.UnabbreviatedNames)
                        F.WriteTo(F.StdOut, "%S\n", un);
                    F.WriteTo(err, "'%S' is too abbreviated: it might mean %d different holons", name, mc);
                    return null;
                }
                if (mc > 0)
                {
                    var de = Dictionaries.Find(ns.Names, searchName);
                    if (de is not null) return (LsHolon?)Dictionaries.ValueForEntry(de);
                }
            }
            if (allowGlobals == false) break;
            ns = Superior(ns);
        }
        return null;
    }

    public static TextStream? ExternalFilename(LsHolon? holon) =>
        (holon is null) || (holon.FileForm == false) ? null : holon.FilePath;

    public void Scan(LsHolonNamespace ns)
    {
        var holonList = ns.Holons;
        foreach (var holon in holonList)
            foreach (var hs in holon.CorrespondingChunk.CodeExcerpt!.SpliceList)
                if ((hs.Type == CodeExcerpts.ExpansionSplice) || (hs.Type == CodeExcerpts.FileExpansionSplice))
                {
                    var err = Str.New();
                    var sanitised = Str.New();
                    SanitiseName(sanitised, hs.Texts[0]);
                    Str.Clear(hs.Texts[0]);
                    Str.Copy(hs.Texts[0], sanitised);

                    var expansion = FindHolon(hs.Texts[0], ns, true, err);
                    if (expansion is not null)
                    {
                        if ((hs.Type == CodeExcerpts.FileExpansionSplice) && (expansion.FileForm == false))
                        {
                            var message = Str.New();
                            F.WriteTo(message, "you used the filename form of holon '%S', but it is not a file holon",
                                hs.Texts[0]);
                            lit.WebErrors.RecordAt(message, hs.Line);
                        }
                        else if ((hs.Type != CodeExcerpts.FileExpansionSplice) && expansion.FileForm)
                        {
                            var message = Str.New();
                            F.WriteTo(message, "you used the non-file way to refer to holon '%S', but it is a file holon",
                                hs.Texts[0]);
                            lit.WebErrors.RecordAt(message, hs.Line);
                        }
                        else
                        {
                            hs.Expansion = expansion;
                        }
                    }
                    else
                    {
                        if (Str.Len(err) > 0)
                        {
                            lit.WebErrors.RecordAt(err, hs.Line);
                        }
                        else
                        {
                            var message = Str.New();
                            F.WriteTo(message, "no such holon as '%S'", hs.Texts[0]);
                            lit.WebErrors.RecordAt(message, hs.Line);
                        }
                    }
                    hs.Texts[0] = null;
                    hs.Type = CodeExcerpts.ExpansionSplice;
                }

        foreach (var holon in holonList)
            foreach (var hs in holon.CorrespondingChunk.CodeExcerpt!.SpliceList)
                if ((hs.Type == CodeExcerpts.ExpansionSplice) || (hs.Type == CodeExcerpts.FileExpansionSplice))
                {
                    var expansion = hs.Expansion;
                    if (expansion is null) continue;
                    if (expansion.PlacedVeryEarly || expansion.PlacedEarly ||
                        expansion.PlacedLate || expansion.PlacedVeryLate)
                        lit.WebErrors.RecordAt(
                            Str.Literal("this line would incorporate a holon marked as early or late"), hs.Line);
                    var user = holon.CorrespondingChunk.Owner;
                    if (holon.AddendumTo is not null) user = holon.AddendumTo.CorrespondingChunk.Owner;
                    HolonUsage? hu = null;
                    foreach (var h in expansion.HolonUsages)
                        if (h.UsedInParagraph == user)
                        {
                            hu = h;
                            break;
                        }
                    if (hu is null)
                    {
                        hu = new HolonUsage { UsedInParagraph = user, Multiplicity = 0 };
                        expansion.HolonUsages.Add(hu);
                    }
                    hu.Multiplicity++;
                }
    }

    public void VetUsage(LsUnit lsu)
    {
        var ns = lsu.LocalHolonNamespace;
        var holonList = ns.Holons;
        foreach (var holon in holonList)
        {
            if ((holon.TopLevel == false) && (holon.HolonUsages.Count == 0) &&
                (holon.AddendumTo is null) && (holon.FileForm == false))
            {
                var message = Str.New();
                F.WriteTo(message, "unused holon '%S'", holon.HolonName);
                lit.WebErrors.RecordWarningAt(message, holon.CorrespondingChunk.OnsetLine);
            }
        }
        foreach (var holon in holonList)
        {
            if ((holon.TopLevel == false) && (holon.AddendumTo is null))
            {
                if (TraverseTerminatedSafely(holon, holon, 0) == false)
                {
                    var message = Str.New();
                    F.WriteTo(message, "holon '%S' tries to include itself", holon.HolonName);
                    lit.WebErrors.RecordAt(message, holon.CorrespondingChunk.OnsetLine);
                }
            }
        }
        NumberParagraphs(lsu);
    }

    private static bool TraverseTerminatedSafely(LsHolon holon, LsHolon forbidden, int depth)
    {
        if ((depth > 0) && (holon == forbidden)) return false;
        foreach (var hu in holon.HolonUsages)
        {
            var user = hu.UsedInParagraph.Holon ?? throw new InternalErrorException("I seem to have misunderstood");
            if (TraverseTerminatedSafely(user, forbidden, depth + 1) == false) return false;
        }
        return true;
    }

    public void NumberParagraphs(LsUnit lsu)
    {
        if ((lsu.Context is not null) &&
            (Conventions.GetInt(lsu.Context, Conventions.ParagraphsNumberedSequentially) != 0))
        {
            var n = 0;
            for (var par = lsu.FirstPar; par is not null; par = par.NextPar)
            {
                n++;
                par.ParagraphNumber = Str.New();
                F.WriteTo(par.ParagraphNumber, "%d", n);
            }
            return;
        }

        foreach (var holon in lsu.LocalHolonNamespace.Holons)
        {
            if ((holon.TopLevel == false) && (holon.AddendumTo is null))
            {
                var par = holon.CorrespondingChunk.Owner;
                foreach (var hu in holon.HolonUsages)
                    if ((par != hu.UsedInParagraph) && (hu.UsedInParagraph.OwningUnit == par.OwningUnit))
                    {
                        SetParent(par, hu.UsedInParagraph);
                        break;
                    }
            }
        }
        for (var par = lsu.FirstPar; par is not null; par = par.NextPar)
            if (par.ParentParagraph is null)
                for (var par2 = par; par2 is not null; par2 = par2.NextPar)
                    if (par2.ParentParagraph is not null)
                    {
                        if (par2.ParentParagraph.AllocationId < par.AllocationId)
                            SetParent(par, par2.ParentParagraph);
                        break;
                    }
        for (var par = lsu.FirstPar; par is not null; par = par.NextPar)
        {
            par.ParagraphNumber = Str.New();
            par.NextChildNumber = 0;
        }
        var topLevel = 1;
        for (var par = lsu.FirstPar; par is not null; par = par.NextPar)
        {
            if (par.ParentParagraph is null)
            {
                F.WriteTo(par.ParagraphNumber, "%d", topLevel++);
                par.NextChildNumber = 1;
            }
            else
            {
                Str.Clear(par.ParagraphNumber);
            }
        }
        for (var par = lsu.FirstPar; par is not null; par = par.NextPar)
            SettleParagraphNumber(par);
    }

    private void SettleParagraphNumber(LsParagraph par)
    {
        if (Str.Len(par.ParagraphNumber) > 0) return;
        F.WriteTo(par.ParagraphNumber, "X");
        if (par.ParentParagraph is not null) SettleParagraphNumber(par.ParentParagraph);
        if (par == par.ParentParagraph) throw new InternalErrorException("paragraph is its own parent");
        Str.Clear(par.ParagraphNumber);
        F.WriteTo(par.ParagraphNumber, "%S.%d", par.ParentParagraph!.ParagraphNumber,
            par.ParentParagraph.NextChildNumber++);
        par.NextChildNumber = 1;
    }

    private static void SetParent(LsParagraph? of, LsParagraph to)
    {
        if (of is null) throw new InternalErrorException("no paragraph");
        if (to == of) throw new InternalErrorException("paragraph parent set to itself");
        of.ParentParagraph = to;
    }
}
