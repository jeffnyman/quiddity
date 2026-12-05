// Ported from inweb, literate module: Chapter 1/Colonies.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>A colony of webs (upstream's <c>ls_colony</c>), registered because colonies are searched in creation order.</summary>
public sealed class LsColony : Allocated
{
    public WclDeclaration Declaration = null!;
    public List<LsColonyMember> Members = [];
    public TextStream Home = Str.New();
    public Pathname? Redirect;
    public TextStream? AssetsPath;
    public Pathname? PatternsPath;
}

/// <summary>A member of a colony (upstream's <c>ls_colony_member</c>).</summary>
public sealed class LsColonyMember
{
    public LsColony Owner = null!;
    public TextStream Name = Str.New();
    public TextStream Path = Str.New();
    public TextStream? WeavePath;
    public TextStream HomeLeaf = Str.New();
    public TextStream DefaultPatternName = Str.New();
    public bool External;
    public WclDeclaration? InternalDeclaration;
    public LsWeb? Loaded;
    public TextStream? NavigationName;
    public WclDeclaration? Navigation;
    public TextStream? Crumbs;
    public List<BreadcrumbRequest> BreadcrumbTail = [];
}

/// <summary>Upstream's <c>breadcrumb_request</c>.</summary>
public sealed class BreadcrumbRequest
{
    public TextStream BreadcrumbText = Str.New();
    public TextStream BreadcrumbLink = Str.New();
}

/// <summary>Colonies of webs (upstream's <c>Colonies::</c>).</summary>
public sealed class Colonies(LiterateModule lit)
{
    private sealed class ColonyReaderState
    {
        public required WclDeclaration D;
        public required LsColony Province;
        public TextStream? Nav;
        public TextStream? Crumbs;
        public TextStream? Pattern;
    }

    private FoundationModule F => lit.Foundation;

    /// <summary>
    /// Finds a function or type of the given name in a web's code, for cross-references
    /// (upstream's search of <c>CodeAnalysis::language_functions_list</c> and of every
    /// <c>language_type</c>): installed by the port of code analysis, and returning the
    /// paragraph declaring it and its name. Without it, nothing is found this way.
    /// </summary>
    public Func<LsWeb, TextStream, (LsParagraph Paragraph, TextStream Name)?>? CodeReferenceResolver { get; set; }

    public static LsColonyMember NewMember(TextStream? name, LsColony c, bool ext)
    {
        var cm = new LsColonyMember { Owner = c, Name = Str.Duplicate(name), External = ext };
        c.Members.Add(cm);
        return cm;
    }

    public LsColonyMember? FindLsColonyMember(LsWeb? w)
    {
        foreach (var c in F.Memory.LoopOver<LsColony>())
        {
            foreach (var cm in c.Members)
            {
                if (cm.Loaded == w) return cm;
                if (cm.InternalDeclaration is not null)
                {
                    var cmw = cm.InternalDeclaration.ObjectDeclared as LsWeb;
                    if (cmw == w)
                    {
                        cm.Loaded = w;
                        return cm;
                    }
                }
                else
                {
                    var f = Filenames.FromText(cm.Path);
                    if (((w!.SingleFile is not null) && Filenames.EqInsensitive(w.SingleFile, f)) ||
                        ((w.ContentsFilename is not null) && Filenames.EqInsensitive(w.ContentsFilename, f)))
                    {
                        cm.Loaded = w;
                        return cm;
                    }
                }
            }
        }
        return null;
    }

    public void FullyLoadMember(LsColonyMember cm)
    {
        if (cm.Loaded is null)
        {
            if (cm.InternalDeclaration is not null)
            {
                cm.Loaded = cm.InternalDeclaration.ObjectDeclared as LsWeb;
            }
            else
            {
                var f = Filenames.FromText(cm.Path);
                Pathname? p = null;
                if (TextFiles.Exists(F, f) == false) p = Pathnames.FromText(cm.Path);
                var d = lit.Wcl.ReadWeb(p, f);
                if (d is not null) cm.Loaded = d.ObjectDeclared as LsWeb;
            }
        }
    }

    public void WebsiteFeature(LsColony c, TextStream? feature, TextStream? value)
    {
        if (Str.Eq(feature, Str.Literal("home")))
        {
            c.Home = Str.New();
            ExpandRelativePath(c.Home, value, c);
        }
        else if (Str.Eq(feature, Str.Literal("assets")))
        {
            c.AssetsPath = Str.Duplicate(value);
        }
        else
        {
            var msg = Str.New();
            F.WriteTo(msg, "no such feature as '%S' in declaration of website", feature);
            F.Errors.FatalWithText("%S", msg);
        }
    }

    public void WebsiteFeatures(LsColony c, TextStream features, TextFilePosition tfp)
    {
        var mr = new MatchResults();
        while (Regexp.Match(mr, features, " *(%C+) \"(%c*?)\" *(%c*)"))
        {
            WebsiteFeature(c, mr.Exp[0], mr.Exp[1]);
            Str.Clear(features);
            Str.Copy(features, mr.Exp[2]);
        }
        if (Str.IsWhitespace(features) == false)
        {
            var msg = Str.New();
            F.WriteTo(msg, "unrecognised matter '%S' in declaration of website", features);
            F.Errors.FatalWithText("%S", msg);
        }
    }

    public void MemberFeature(LsColonyMember cm, TextStream? feature, TextStream? value)
    {
        if (Str.Eq(feature, Str.Literal("at")))
        {
            ExpandRelativePath(cm.Path, value, cm.Owner);
        }
        else if (Str.Eq(feature, Str.Literal("pattern")))
        {
            Str.Clear(cm.DefaultPatternName);
            Str.Copy(cm.DefaultPatternName, value);
        }
        else if (Str.Eq(feature, Str.Literal("navigation")))
        {
            cm.NavigationName = Str.Duplicate(value);
        }
        else if (Str.Eq(feature, Str.Literal("breadcrumbs")))
        {
            cm.Crumbs = Str.Duplicate(value);
        }
        else if (Str.Eq(feature, Str.Literal("to")))
        {
            Str.Clear(cm.HomeLeaf);
            cm.WeavePath = Str.New();
            F.WriteTo(cm.WeavePath, "%S", value);
            var mr = new MatchResults();
            if (Regexp.Match(mr, cm.WeavePath, "(%c*)/(%c*?.%C+?)"))
            {
                Str.Clear(cm.WeavePath);
                Str.Copy(cm.WeavePath, mr.Exp[0]);
                Str.Copy(cm.HomeLeaf, mr.Exp[1]);
            }
            else if (Regexp.Match(mr, cm.WeavePath, "(%c*?.%C+?)"))
            {
                Str.Clear(cm.WeavePath);
                Str.Copy(cm.HomeLeaf, mr.Exp[0]);
            }
        }
        else
        {
            var msg = Str.New();
            F.WriteTo(msg, "no such feature as '%S' in declaration of colony member '%S'", feature, cm.Name);
            F.Errors.FatalWithText("%S", msg);
        }
    }

    private void MemberFeatures(LsColonyMember cm, TextStream features, ColonyReaderState crs, TextFilePosition tfp)
    {
        var mr = new MatchResults();
        while (Regexp.Match(mr, features, " *(%C+) \"(%c*?)\" *(%c*)"))
        {
            MemberFeature(cm, mr.Exp[0], mr.Exp[1]);
            Str.Clear(features);
            Str.Copy(features, mr.Exp[2]);
        }
        if (Str.IsWhitespace(features) == false)
        {
            var msg = Str.New();
            F.WriteTo(msg, "unrecognised matter '%S' in declaration of colony member '%S'", features, cm.Name);
            F.Errors.FatalWithText("%S", msg);
        }
        MemberComplete(cm, crs, tfp);
    }

    private void DefaultFeature(TextStream? feature, TextStream? value, ColonyReaderState crs)
    {
        if (Str.Eq(feature, Str.Literal("at")))
        {
            F.Errors.Fatal("'at' cannot be set in the default settings");
        }
        else if (Str.Eq(feature, Str.Literal("pattern")))
        {
            crs.Pattern = Str.Duplicate(value);
        }
        else if (Str.Eq(feature, Str.Literal("navigation")))
        {
            crs.Nav = Str.Duplicate(value);
        }
        else if (Str.Eq(feature, Str.Literal("breadcrumbs")))
        {
            crs.Crumbs = Str.Duplicate(value);
        }
        else if (Str.Eq(feature, Str.Literal("to")))
        {
            F.Errors.Fatal("'to' cannot be set in the default settings");
        }
        else
        {
            var msg = Str.New();
            F.WriteTo(msg, "no such feature as '%S' the default settings", feature);
            F.Errors.FatalWithText("%S", msg);
        }
    }

    private void DefaultFeatures(TextStream features, ColonyReaderState crs, TextFilePosition tfp)
    {
        var mr = new MatchResults();
        while (Regexp.Match(mr, features, " *(%C+) \"(%c*?)\" *(%c*)"))
        {
            DefaultFeature(mr.Exp[0], mr.Exp[1], crs);
            Str.Clear(features);
            Str.Copy(features, mr.Exp[2]);
        }
        if (Str.IsWhitespace(features) == false)
        {
            var msg = Str.New();
            F.WriteTo(msg, "unrecognised matter '%S' in declaration of default settings", features);
            F.Errors.FatalWithText("%S", msg);
        }
    }

    private void MemberComplete(LsColonyMember cm, ColonyReaderState crs, TextFilePosition tfp)
    {
        foreach (var x in cm.Owner.Declaration.Declarations)
            if (x.DeclarationType == Wcl.WebType)
                if (Str.EqInsensitive(x.Name, cm.Name))
                {
                    cm.InternalDeclaration = x;
                    if (Str.Len(cm.Path) > 0)
                        F.Errors.WithText("colony member %S is defined inside the Colony declaration, so cannot be 'at' anywhere", cm.Name);
                    break;
                }

        if ((cm.InternalDeclaration is null) && (Str.Len(cm.Path) == 0))
        {
            var at = Str.New();
            F.WriteTo(at, "%S.inwebc", cm.Name);
            MemberFeature(cm, Str.Literal("at"), at);
        }

        if (cm.WeavePath is null)
        {
            var to = Str.New();
            F.WriteTo(to, "%S", cm.Name);
            MemberFeature(cm, Str.Literal("to"), to);
        }

        Filename? f = null;
        Pathname? p = null;
        if (cm.InternalDeclaration is null)
        {
            f = Filenames.FromText(cm.Path);
            p = Pathnames.FromText(cm.Path);
            if (TextFiles.Exists(F, f)) p = null;
            else if (Directories.Exists(F, p)) f = null;
            else F.Errors.WithText("colony member not found at %S", cm.Path);
        }

        if (Str.Len(cm.HomeLeaf) == 0)
        {
            if (cm.InternalDeclaration is not null)
            {
                cm.HomeLeaf = Str.Duplicate(Str.Literal("index.html"));
            }
            else if (f is not null)
            {
                Str.Clear(cm.HomeLeaf);
                Filenames.WriteUnextendedLeafname(cm.HomeLeaf, f);
                F.WriteTo(cm.HomeLeaf, ".html");
            }
            else
            {
                cm.HomeLeaf = Str.Duplicate(Str.Literal("index.html"));
            }
        }

        if (Str.Len(cm.DefaultPatternName) == 0)
            cm.DefaultPatternName = Str.Duplicate(crs.Pattern);
        if ((Str.Len(cm.NavigationName) == 0) && (Str.Len(crs.Nav) > 0))
            cm.NavigationName = Str.Duplicate(crs.Nav);

        var mr2 = new MatchResults();
        var bc = Str.New();
        cm.Crumbs ??= Str.Duplicate(crs.Crumbs);
        F.WriteTo(bc, "%S", cm.Crumbs);
        while (Regexp.Match(mr2, bc, "(%c*?) > (%c*)"))
        {
            AddCrumb(cm.BreadcrumbTail, mr2.Exp[0], tfp);
            Str.Clear(bc);
            Str.Copy(bc, mr2.Exp[1]);
        }
        AddCrumb(cm.BreadcrumbTail, bc, tfp);
    }

    public LsColony ParseDeclaration(WclDeclaration d)
    {
        var c = F.Memory.Create<LsColony>();
        c.Declaration = d;
        c.Home = Str.New();
        c.Redirect = null;
        ExpandRelativePath(c.Home, Str.Literal("docs"), c);
        c.AssetsPath = null;
        c.PatternsPath = null;
        var crs = new ColonyReaderState { D = d, Province = c };

        var tfp = d.BodyPosition.Clone();
        foreach (var l in d.DeclarationLines.ToList())
        {
            var line = Str.New();
            Str.Copy(line, l);
            ReadLine(line, tfp, crs);
            tfp.LineCount++;
        }
        d.ObjectDeclared = c;
        return c;
    }

    public void ResolveDeclaration(WclDeclaration d)
    {
        var c = (LsColony)d.ObjectDeclared!;
        foreach (var cm in c.Members)
        {
            if (cm.Navigation is null)
            {
                var n = lit.Wcl.ResolveResource(d, Wcl.NavigationType, cm.NavigationName);
                if (n is not null)
                {
                    cm.Navigation = n;
                    cm.NavigationName = Str.Duplicate(n.Name);
                }
                else if (Str.Len(cm.NavigationName) > 0)
                {
                    var msg = Str.New();
                    F.WriteTo(msg, "web needs a navigation element called '%S', but I can't find any declaration of this",
                        cm.NavigationName);
                    Wcl.Error(d, d.DeclarationPosition, msg);
                }
            }
            if (cm.InternalDeclaration is not null)
                FullyLoadMember(cm);
        }
        if (c.AssetsPath is null) WebsiteFeature(c, Str.Literal("assets"), Str.Literal("docs-assets"));
        if (c.PatternsPath is not null)
        {
            var pm = lit.Patterns.ParseDirectory(c.PatternsPath);
            if (pm is not null) lit.Wcl.MergeWithin(pm, d);
        }
        lit.Conventions.SetLevel(d, Conventions.ColonyLevel);
    }

    private void ReadLine(TextStream line, TextFilePosition tfp, ColonyReaderState crs)
    {
        var c = crs.Province;

        Str.TrimWhiteSpace(line);
        if (Str.Len(line) == 0) return;
        if (Str.GetFirstChar(line) == '#') return;

        var mr = new MatchResults();
        if (Regexp.Match(mr, line, "to: \"*(%C+)\" *(%c*)"))
        {
            WebsiteFeature(c, Str.Literal("home"), mr.Exp[0]);
            WebsiteFeatures(c, mr.Exp[1]!, tfp);
        }
        else if (Regexp.Match(mr, line, "member: \"*(%C+)\" *(%c*)"))
        {
            var cm = NewMember(mr.Exp[0], c, false);
            MemberFeatures(cm, mr.Exp[1]!, crs, tfp);
        }
        else if (Regexp.Match(mr, line, "external: \"*(%C+)\" *(%c*)"))
        {
            var cm = NewMember(mr.Exp[0], c, true);
            MemberFeatures(cm, mr.Exp[1]!, crs, tfp);
        }
        else if (Regexp.Match(mr, line, "default: *(%c*)"))
        {
            DefaultFeatures(mr.Exp[0]!, crs, tfp);
        }
        else if (Regexp.Match(mr, line, "using: *\"(%c*)\" *"))
        {
            var path = Str.New();
            ExpandRelativePath(path, mr.Exp[0], c);
            var f = Filenames.FromText(path);
            var d = lit.Wcl.ReadAnything(f);
            if (d is not null) lit.Wcl.MergeWithin(d, c.Declaration);
        }
        else if (Regexp.Match(mr, line, "patterns: *\"(%c*)\" *"))
        {
            var path = Str.New();
            ExpandRelativePath(path, mr.Exp[0], c);
            c.PatternsPath = Pathnames.FromText(path);
        }
        else
        {
            F.Errors.InTextFile("unable to read colony member", tfp);
        }
    }

    public static Pathname? BasePathname(LsColony? c)
    {
        Pathname? p = null;
        Filename? f = null;
        if (c is not null)
        {
            p = c.Declaration.AssociatedPath;
            f = c.Declaration.AssociatedFile;
        }
        if ((p is null) && (f is not null)) p = Filenames.Up(f);
        return p;
    }

    public void ExpandRelativePath(TextStream? output, TextStream? from, LsColony? c) =>
        ExpandRelativePathTo(output, from, c, BasePathname(c));

    public void ExpandRelativePathTo(TextStream? output, TextStream? from, LsColony? c, Pathname? p)
    {
        if (Str.Len(from) == 0)
        {
            F.WriteTo(output, "%p", p);
            return;
        }
        while (Str.BeginsWith(from, Str.Literal("../")) &&
            Str.Ne(Pathnames.DirectoryName(p), Str.Literal(".")) &&
            Str.Ne(Pathnames.DirectoryName(p), Str.Literal("..")) &&
            (Str.Len(Pathnames.DirectoryName(p)) > 0))
        {
            p = Pathnames.Up(p);
            Str.DeleteFirstCharacter(from);
            Str.DeleteFirstCharacter(from);
            Str.DeleteFirstCharacter(from);
        }
        var route = Str.New();
        if (p is not null) F.WriteTo(route, "%p", p);
        if (Str.Len(route) > 0) F.WriteTo(route, "/");
        F.WriteTo(output, "%S%S", route, from);
    }

    public static void AddCrumb(List<BreadcrumbRequest> l, TextStream? spec, TextFilePosition tfp) =>
        l.Add(RequestBreadcrumb(spec));

    public static BreadcrumbRequest RequestBreadcrumb(TextStream? arg)
    {
        var br = new BreadcrumbRequest();
        var mr = new MatchResults();
        if (Regexp.Match(mr, arg, "(%c*?): *(%c*)"))
        {
            br.BreadcrumbText = Str.Duplicate(mr.Exp[0]);
            br.BreadcrumbLink = Str.Duplicate(mr.Exp[1]);
        }
        else
        {
            br.BreadcrumbText = Str.Duplicate(arg);
            br.BreadcrumbLink = Str.Duplicate(arg);
            Str.Concatenate(br.BreadcrumbLink, Str.Literal(".html"));
        }
        return br;
    }

    public void DropInitialBreadcrumbs(TextStream? output, LsColony? context, Filename f, List<BreadcrumbRequest> crumbs)
    {
        foreach (var br in crumbs)
        {
            var url = Str.New();
            LinkUrl(url, context, br.BreadcrumbLink, f);
            WriteBreadcrumb(output, br.BreadcrumbText, url);
        }
    }

    public void WriteBreadcrumb(TextStream? output, TextStream? text, TextStream? link)
    {
        var html = F.Html;
        if (link is not null)
        {
            html.Open(output, "li");
            html.BeginLink(output, link);
            F.WriteTo(output, "%S", text);
            html.EndLink(output);
            html.Close(output, "li");
        }
        else
        {
            html.Open(output, "li");
            html.Open(output, "b");
            F.WriteTo(output, "%S", text);
            html.Close(output, "b");
            html.Close(output, "li");
        }
    }

    public static void ParseNavDeclaration(WclDeclaration d)
    {
    }

    public static void ResolveNavDeclaration(WclDeclaration d)
    {
    }

    public static LsColonyMember? Find(LsColony? c, TextStream? t)
    {
        if (c is not null)
            foreach (var cm in c.Members)
                if (Str.EqInsensitive(t, cm.Name))
                    return cm;
        return null;
    }

    public LsModule? AsModule(LsColonyMember cm, LsLine? lst, LsWeb? wm)
    {
        if (cm.Loaded is null)
        {
            if ((wm is not null) && Str.EqInsensitive(wm.MainModule.ModuleName, cm.Name))
                cm.Loaded = wm;
        }
        if (cm.Loaded is null)
        {
            if (wm is not null)
                foreach (var m in wm.MainModule.Dependencies)
                    if (Str.EqInsensitive(m.ModuleName, cm.Name))
                        cm.Loaded = wm;
        }
        if (cm.Loaded is null) FullyLoadMember(cm);
        if (cm.Loaded is null)
        {
            var err = Str.New();
            F.WriteTo(err, "unable to load '%S'", cm.Name);
            lit.WebErrors.IssueAt(err, lst);
            return null;
        }
        return cm.Loaded.MainModule;
    }

    public static Pathname? Home(LsColony? c)
    {
        if (c is not null)
        {
            if (c.Redirect is not null) return c.Redirect;
            return Pathnames.FromText(c.Home);
        }
        return Pathnames.FromText(Str.Literal("docs"));
    }

    public Pathname? AssetsPathWrt(LsColony? c, LsWeb? w, Pathname? home)
    {
        if (c is not null)
        {
            var wrt = home;
            var path = Str.New();
            ExpandRelativePathTo(path, c.AssetsPath, c, wrt);
            return Pathnames.FromText(path);
        }
        if ((w is not null) && (w.SingleFile is not null))
        {
            var wrt = Filenames.Up(w.SingleFile);
            if (WeavingDetails.GetRedirectWeavesTo(w) is not null)
                wrt = WeavingDetails.GetRedirectWeavesTo(w);
            var path = Str.New();
            Filenames.WriteUnextendedLeafname(path, w.SingleFile);
            F.WriteTo(path, "-assets");
            return Pathnames.Down(wrt, path);
        }
        var h = WeavingDetails.GetRedirectWeavesTo(w!);
        h ??= lit.WebStructure.WovenFolder(w!, 5);
        return Pathnames.Down(h, Str.Literal("assets"));
    }

    public Pathname? AssetsPath(LsColony? c, LsWeb? w) => AssetsPathWrt(c, w, Home(c));

    public Pathname? WeavePathWrt(LsColonyMember cm, Pathname? home)
    {
        var c = cm.Owner;
        var path = Str.New();
        ExpandRelativePathTo(path, cm.WeavePath, c, home);
        return Pathnames.FromText(path);
    }

    public Pathname? WeavePath(LsColonyMember cm) => WeavePathWrt(cm, Home(cm.Owner));

    /// <summary>
    /// Upstream's <c>Colonies::resolve_reference_in_weave</c>: <paramref name="ext"/> is set if the
    /// reference is to something outside the colony.
    /// </summary>
    public bool ResolveReferenceInWeave(LsColony? c, TextStream? url, TextStream? title,
        Filename? forHtmlFile, TextStream? text, LsWeb? wm, LsLine? lst, out bool ext)
    {
        bool r;
        var mr = new MatchResults();
        if (Regexp.Match(mr, text, "(%c+?) -> (%c+)"))
        {
            r = ResolveReferenceInWeaveInner(c, url, null, forHtmlFile, mr.Exp[1], wm, lst, out ext);
            F.WriteTo(title, "%S", mr.Exp[0]);
        }
        else
        {
            r = ResolveReferenceInWeaveInner(c, url, title, forHtmlFile, text, wm, lst, out ext);
        }
        return r;
    }

    private bool ResolveReferenceInWeaveInner(LsColony? c, TextStream? url, TextStream? title,
        Filename? forHtmlFile, TextStream? text, LsWeb? wm, LsLine? lst, out bool ext)
    {
        ext = false;
        var fromM = wm?.MainModule;
        var searchM = fromM;
        LsColonyMember? searchCm;
        var external = false;

        // Is it an external URL?
        {
            var mr = new MatchResults();
            if (Regexp.Match(mr, text, "https*://%c*"))
            {
                F.WriteTo(url, "%S", text);
                F.WriteTo(title, "%S", text);
                ext = true;
                return true;
            }
            int wsc = 0, dc = 0;
            for (var i = 0; i < Str.Len(text); i++)
            {
                var ch = Str.GetAt(text, i);
                if (Characters.IsWhitespace(ch)) wsc++;
                if (ch == '.') dc++;
            }
            if ((wsc == 0) && (dc > 0))
            {
                F.WriteTo(url, "%S", text);
                F.WriteTo(title, "%S", text);
                ext = true;
                return true;
            }
        }

        // Is it the name of a member of our colony?
        searchCm = Find(c, text);
        if (searchCm is not null)
        {
            var foundM = AsModule(searchCm, lst, wm);
            if (foundM is null) return false;
            var foundC = foundM.Chapters.Count > 0 ? foundM.Chapters[0] : null;
            if (foundC is null) throw new InternalErrorException("module without chapters");
            var foundSm = foundC.Sections.Count > 0 ? foundC.Sections[0] : null;
            if (foundSm is null) throw new InternalErrorException("chapter without sections");
            F.WriteTo(title, "%S", searchCm.Name);
            WriteFoundUrl(url, title, forHtmlFile, searchCm, foundM, fromM, foundSm, true);
            return true;
        }

        // Is it the name of a member of our colony, followed by a colon?
        {
            var mr = new MatchResults();
            if (Regexp.Match(mr, text, "(%c*?): (%c*)"))
            {
                searchCm = Find(c, mr.Exp[0]);
                if (searchCm is not null)
                {
                    var foundM0 = AsModule(searchCm, lst, wm);
                    if (foundM0 is not null)
                    {
                        searchM = foundM0;
                        text = Str.Duplicate(mr.Exp[1]);
                        external = true;
                    }
                }
            }
        }

        LsModule? foundM2 = null;
        LsSection? foundS = null;
        var bareModuleName = false;

        var n = lit.WebModules.NamedReference(ref foundM2, ref foundS, ref bareModuleName,
            null, searchM, text, false, false);
        foundM2 = null; foundS = null; bareModuleName = false;
        var ns = lit.WebModules.NamedReference(ref foundM2, ref foundS, ref bareModuleName,
            null, searchM, text, false, true);
        var sectionsOnly = (n > 1) && (ns == 1);

        foundM2 = null; foundS = null; bareModuleName = false;
        n = lit.WebModules.NamedReference(ref foundM2, ref foundS, ref bareModuleName,
            title, searchM, text, false, sectionsOnly);

        if (n == 0)
        {
            if ((external == false) && (wm is not null) && (CodeReferenceResolver is not null))
            {
                var found = CodeReferenceResolver(wm, text!);
                if (found is { } hit)
                {
                    ParagraphUrl(url, hit.Paragraph, forHtmlFile, c);
                    F.WriteTo(title, "%S", hit.Name);
                    return true;
                }
            }
            var err = Str.New();
            F.WriteTo(err, "Can't find the cross-reference '%S'", text);
            lit.WebErrors.IssueAt(err, lst);
            return false;
        }
        if (n > 1)
        {
            lit.WebErrors.IssueAt(Str.Literal("Multiple cross-references might be meant here"), lst);
            lit.WebModules.NamedReference(ref foundM2, ref foundS, ref bareModuleName,
                title, searchM, text, true, false);
            return false;
        }
        WriteFoundUrl(url, title, forHtmlFile, searchCm, foundM2, fromM, foundS, bareModuleName);
        return true;
    }

    private void WriteFoundUrl(TextStream? url, TextStream? title, Filename? forHtmlFile,
        LsColonyMember? searchCm, LsModule? foundM, LsModule? fromM, LsSection? foundSm, bool bareModuleName)
    {
        if (foundM is null) throw new InternalErrorException("could not locate M");
        if (searchCm is not null)
        {
            var from = Filenames.Up(forHtmlFile);
            var to = WeavePath(searchCm);
            Pathnames.RelativeUrl(url, from, to);
            if (bareModuleName) F.WriteTo(url, "%S", searchCm.HomeLeaf);
            else if (foundSm is not null) SectionUrl(url, foundSm);
            if (bareModuleName == false)
                F.WriteTo(title, " (in %S)", searchCm.Name);
        }
        else
        {
            if (foundM == fromM)
            {
                SectionUrl(url, foundSm);
            }
            else
            {
                F.WriteTo(url, "../%S-module/", foundM.ModuleName);
                SectionUrl(url, foundSm);
                if (bareModuleName == false)
                    F.WriteTo(title, " (in %S)", foundM.ModuleName);
            }
        }
    }

    public void LinkUrl(TextStream? output, LsColony? context, TextStream? linkText, Filename f)
    {
        var mr = new MatchResults();
        if (Regexp.Match(mr, linkText, " *//(%c+)// *"))
            ReferenceUrl(output, context, mr.Exp[0], f);
        else
            F.WriteTo(output, "%S", linkText);
    }

    public void ReferenceUrl(TextStream? output, LsColony? context, TextStream? linkText, Filename f)
    {
        var title = Str.New();
        var url = Str.New();
        if (ResolveReferenceInWeave(context, url, title, f, linkText, null, null, out _))
            F.WriteTo(output, "%S", url);
        else
            F.WriteTo(F.StdOut, "Warning: unable to resolve reference '%S' in navigation\n", linkText);
    }

    public void SectionUrl(TextStream? output, LsSection? s)
    {
        if (s is null) throw new InternalErrorException("unwoven section");
        var f = WeavingDetails.GetSectionWeaveTo(s);
        if (f is not null)
        {
            F.WriteTo(output, "%S", Filenames.GetLeafname(f));
        }
        else
        {
            var range = WebRanges.Of(s);
            for (var i = 0; i < Str.Len(range); i++)
            {
                var ch = Str.GetAt(range, i);
                Streams.PutC((ch == '/') || (ch == ' ') ? '-' : ch, output);
            }
            F.WriteTo(output, ".html");
        }
    }

    public void ParagraphUrl(TextStream? output, LsParagraph? par, Filename? from, LsColony? context)
    {
        if (from is null) throw new InternalErrorException("no from file");
        if (par is null) throw new InternalErrorException("no para");
        var toS = LiterateSource.SectionOfPar(par)!;
        var toM = toS.OwningChapter.OwningModule!;
        if (Str.Ne(toM.ModuleName, Str.Literal("(main)")))
        {
            var toC = Find(context, toM.ModuleName);
            if (toC is not null)
            {
                var fromPath = Filenames.Up(from);
                var toPath = WeavePath(toC);
                Pathnames.RelativeUrl(output, fromPath, toPath);
            }
            else
            {
                F.WriteTo(F.StdOut, "Warning: a link in the weave will work only if '%S' appears in the colony file\n",
                    toM.ModuleName);
            }
        }
        SectionUrl(output, toS);
        F.WriteTo(output, "#");
        ParagraphAnchor(output, par);
    }

    public void ParagraphAnchor(TextStream? output, LsParagraph? par)
    {
        if (par is null) throw new InternalErrorException("no para");
        F.WriteTo(output, "%S", LiterateSource.ParOrnament(par));
        F.WriteTo(output, "P");
        var n = par.ParagraphNumber;
        for (var i = 0; i < Str.Len(n); i++)
        {
            var ch = Str.GetAt(n, i);
            if (ch == '.') F.WriteTo(output, "_");
            else Streams.PutC(ch, output);
        }
    }
}
