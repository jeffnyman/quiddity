// Ported from inweb, literate module: Chapter 1/Web Modules.w and Chapter 1/Web Ranges.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>A module of a web (upstream's <c>ls_module</c>).</summary>
public sealed class LsModule
{
    public const int ReadingWebOrigin = 0;
    public const int MakefileToolOrigin = 1;
    public const int MakefileWebOrigin = 2;
    public const int MakefileModuleOrigin = 3;

    public Pathname? ModuleLocation;
    public TextStream ModuleName = Str.New();
    public List<LsModule> Dependencies = [];
    public TextStream ModuleTag = Str.Literal("miscellaneous");
    public int OriginMarker;
    public List<LsChapter> Chapters = [];
}

/// <summary>Modules of webs (upstream's <c>WebModules::</c>).</summary>
public sealed class WebModules(LiterateModule lit)
{
    private FoundationModule F => lit.Foundation;

    public static LsModule New(TextStream? name, Pathname? at, int m) =>
        new() { ModuleLocation = at, ModuleName = Str.Duplicate(name), OriginMarker = m };

    public static LsModule CreateMainModule(LsWeb w) =>
        New(Str.Literal("(main)"), w.PathToWeb, LsModule.ReadingWebOrigin);

    public static void AddChapter(LsModule a, LsChapter c)
    {
        c.OwningModule = a;
        a.Chapters.Add(c);
    }

    public static Filename ContentsFilename(LsModule a) => Filenames.In(a.ModuleLocation, Str.Literal("Contents.w"));

    public static void Dependency(LsModule? a, LsModule? b)
    {
        if ((a is null) || (b is null)) throw new InternalErrorException("no module");
        a.Dependencies.Add(b);
    }

    public LsModule? Find(LsWeb? ws, TextStream? name)
    {
        var t = Str.New();
        F.WriteTo(t, "%S-module", name);
        var tries = new Pathname?[3];
        tries[0] = ws?.PathToWeb;
        tries[1] = tries[0] is not null ? Pathnames.Up(tries[0]) : null;
        tries[2] = F.PathToInweb();
        var n = 2;
        if (Str.Eq(name, Str.Literal("foundation")) || Str.Eq(name, Str.Literal("literate"))) n = 3;
        for (var i = 0; i < n; i++)
        {
            var p = Pathnames.FromTextRelative(tries[i], t);
            if ((p is not null) && Exists(F, p))
            {
                var q = Pathnames.FromText(name);
                var m = New(Pathnames.DirectoryName(q), p, LsModule.ReadingWebOrigin);
                Dependency(ws!.MainModule, m);
                return m;
            }
        }
        return null;
    }

    public static bool Exists(FoundationModule f, Pathname p) => WebStructure.DirectoryLooksLikeAWeb(f, p);

    /// <summary>
    /// Upstream's <c>WebModules::named_reference</c>: looks for a module, chapter or section
    /// called <paramref name="text"/>, returning how many were found and the first.
    /// </summary>
    public int NamedReference(ref LsModule? returnM, ref LsSection? returnSm, ref bool namedAsModule,
        TextStream? title, LsModule? fromM, TextStream? text, bool list, bool sectionsOnly)
    {
        returnM = null;
        returnSm = null;
        namedAsModule = false;

        var finds = 0;
        if (fromM is null) return 0;
        var mr = new MatchResults();
        TextStream? seek;
        TextStream? seekModule;
        if (Regexp.Match(mr, text, "(%C+?): *(%c+?) *"))
        {
            seekModule = mr.Exp[0];
            seek = mr.Exp[1];
        }
        else
        {
            seekModule = fromM.ModuleName;
            seek = text;
        }
        foreach (var m in fromM.Dependencies)
            if (Str.EqInsensitive(m.ModuleName, seekModule))
                SearchModule(m, seek, ref finds, ref returnM, ref returnSm, ref namedAsModule, title, list, sectionsOnly);
        seek = text;

        for (var stage = 1; (finds == 0) && (stage <= 2); stage++)
        {
            if (stage == 1)
                SearchModule(fromM, seek, ref finds, ref returnM, ref returnSm, ref namedAsModule, title, list, sectionsOnly);
            if (stage == 2)
                foreach (var m in fromM.Dependencies)
                    SearchModule(m, seek, ref finds, ref returnM, ref returnSm, ref namedAsModule, title, list, sectionsOnly);
        }
        return finds;
    }

    private void SearchModule(LsModule? m, TextStream? seek, ref int finds, ref LsModule? returnM,
        ref LsSection? returnSm, ref bool namedAsModule, TextStream? title, bool list, bool sectionsOnly)
    {
        if (m is null) throw new InternalErrorException("no module");
        if (Str.EqInsensitive(m.ModuleName, seek))
        {
            finds++;
            if (finds == 1)
            {
                var c = m.Chapters.Count > 0 ? m.Chapters[0] : null;
                returnM = m;
                returnSm = c!.Sections.Count > 0 ? c.Sections[0] : null;
                namedAsModule = true;
                F.WriteTo(title, "the %S module", m.ModuleName);
            }
            if (list) F.WriteTo(F.StdErr, "(%d)  Module '%S'\n", finds, m.ModuleName);
        }
        foreach (var cm in m.Chapters)
        {
            if ((sectionsOnly == false) &&
                (Str.EqInsensitive(cm.ChTitle, seek) ||
                 Str.EqInsensitive(cm.ChBasicTitle, seek) ||
                 Str.EqInsensitive(cm.ChDecoratedTitle, seek)))
            {
                finds++;
                if (finds == 1)
                {
                    returnM = m;
                    returnSm = cm.Sections.Count > 0 ? cm.Sections[0] : null;
                    F.WriteTo(title, "%S", cm.ChTitle);
                }
                if (list) F.WriteTo(F.StdErr, "(%d)  Chapter '%S' of module '%S'\n", finds, cm.ChTitle, m.ModuleName);
            }
            foreach (var sm in cm.Sections)
            {
                if (Str.EqInsensitive(sm.SectTitle, seek))
                {
                    finds++;
                    if (finds == 1)
                    {
                        returnM = m;
                        returnSm = sm;
                        F.WriteTo(title, "%S", sm.SectTitle);
                    }
                    if (list)
                        F.WriteTo(F.StdErr, "(%d)  Section '%S' in chapter '%S' of module '%S'\n",
                            finds, sm.SectTitle, cm.ChTitle, m.ModuleName);
                }
            }
        }
    }
}

/// <summary>Ranges, the short names of sections (upstream's <c>WebRanges::</c>).</summary>
public static class WebRanges
{
    public static TextStream Of(LsSection? s)
    {
        if (s is null) throw new InternalErrorException("no section");
        if (Str.Len(s.SectRange) == 0)
        {
            var w = s.OwningChapter.OwningWeb ?? throw new InternalErrorException("unowned section");
            var sequential = Conventions.GetInt(w, Conventions.SectionsNumberedSequentially) != 0;
            var sectionCounter = -1;
            var chapterCount = 0;
            foreach (var c0 in w.Chapters)
            {
                chapterCount++;
                var cn = 1;
                foreach (var cs in c0.Sections)
                {
                    if (s == cs) sectionCounter = cn;
                    cn++;
                }
            }
            if (sectionCounter < 0) throw new InternalErrorException("section not in web");
            var c = s.OwningChapter;
            if (sequential)
            {
                if (chapterCount > 1) { Str.Concatenate(s.SectRange, c.ChRange); Streams.PutC('/', s.SectRange); }
                Streams.PutC('s', s.SectRange);
                AppendNumber(s.SectRange, sectionCounter);
            }
            else
            {
                var from = s.SectTitle;
                var lettersFromEachWord = 5;
                do
                {
                    Str.Clear(s.SectRange);
                    if (chapterCount > 1) { Str.Concatenate(s.SectRange, c.ChRange); Streams.PutC('/', s.SectRange); }
                    int sn = 0, sw = Str.Len(s.SectRange);
                    if (Platform.IsFolderSeparator(Str.GetAt(from, sn))) sn++;
                    var lettersFromCurrentWord = 0;
                    while ((Str.GetAt(from, sn) != 0) && (Str.GetAt(from, sn) != '.'))
                    {
                        if ((Str.GetAt(from, sn) == ' ') || (Str.GetAt(from, sn) == '_'))
                        {
                            lettersFromCurrentWord = 0;
                        }
                        else if (lettersFromCurrentWord < lettersFromEachWord)
                        {
                            if (Str.GetAt(from, sn) != '-')
                            {
                                var l = Characters.ToLower(Str.GetAt(from, sn));
                                if ((lettersFromCurrentWord == 0) ||
                                    ((l != 'a') && (l != 'e') && (l != 'i') && (l != 'o') && (l != 'u')))
                                {
                                    Str.PutAt(s.SectRange, sw++, l);
                                    Str.PutAt(s.SectRange, sw, 0);
                                    lettersFromCurrentWord++;
                                }
                            }
                        }
                        sn++;
                    }
                    if (--lettersFromEachWord == 0) break;
                } while (Str.Len(s.SectRange) > 5);

                var originalRange = Str.New();
                Str.Copy(originalRange, s.SectRange);
                int disnum = 0;
                bool collision;
                do
                {
                    if (disnum++ > 0)
                    {
                        int ldn;
                        if (disnum >= 1000) ldn = 3;
                        else if (disnum >= 100) ldn = 2;
                        else if (disnum >= 10) ldn = 1;
                        else ldn = 0;
                        Str.Clear(s.SectRange);
                        Str.Concatenate(s.SectRange, originalRange);
                        Str.Truncate(s.SectRange, Str.Len(s.SectRange) - ldn);
                        AppendNumber(s.SectRange, disnum);
                    }
                    collision = false;
                    foreach (var c2 in w.Chapters)
                    {
                        foreach (var s2 in c2.Sections)
                            if ((s2 != s) && Str.Eq(s2.SectRange, s.SectRange))
                            {
                                collision = true;
                                break;
                            }
                    }
                } while (collision);
            }
        }
        return s.SectRange;
    }

    private static void AppendNumber(TextStream s, int n)
    {
        foreach (var c in n.ToString(System.Globalization.CultureInfo.InvariantCulture)) Streams.PutC(c, s);
    }
}
