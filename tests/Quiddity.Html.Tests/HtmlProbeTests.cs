using System.Text;
using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Html.Tests;

/// <summary>
/// Reproduces, call by call, the oracle probe <c>Data/html-probe.c</c>, which runs the
/// html module of the reference build of <c>inter</c>: once over a crafted installation
/// (<c>Data/html</c>: installed files varying by platform, cross-references, documentation
/// fragments and localisation files with their edge cases, paste buttons, source links
/// and page headers), and once over the real installation in <c>upstream/Internal</c>,
/// rendering every text of the English index localisation. The transcripts (standard
/// output, standard error and the debugging log together) must be identical, once the
/// absolute paths used here are written as the relative paths the probe was given.
/// </summary>
public sealed class HtmlProbeTests
{
    private static readonly string RepositoryRoot = FindRepositoryRoot();

    private static readonly string DataDirectory =
        Path.Combine(RepositoryRoot, "tests", "Quiddity.Html.Tests", "Data").Replace('\\', '/');

    private readonly FoundationModule f;
    private readonly TextStream o;
    private readonly WordsModule w;
    private readonly HtmlModule h;

    public HtmlProbeTests()
    {
        o = Streams.NewInMemory();
        // The probe runs in the inter build, which includes words and html without the
        // modules which install callbacks into them.
        f = new FoundationModule(o, o, new ToolIdentity("inter", "inter", "", "", "")) { PlatformName = "linux" };
        var nonterminals = new HtmlNonterminals();
        w = new WordsModule(f, nonterminals.Register);
        h = new HtmlModule(f, w, nonterminals);
        f.DebugLog = o;
    }

    [Fact]
    public void CraftedInstallationMatchesOracleTranscript()
    {
        var data = DataDirectory + "/html";
        SetInternal(data + "/Internal");
        Crafted(data);
        Compare("html-oracle.txt");
    }

    [Fact]
    public void RealInstallationMatchesOracleTranscript()
    {
        SetInternal(RepositoryRoot.Replace('\\', '/') + "/upstream/Internal");
        Real(RepositoryRoot.Replace('\\', '/') +
            "/upstream/Internal/Extensions/Graham Nelson/English Language.i7xd/Materials/Languages/English/Index.txt");
        Compare("html-real-oracle.txt");
    }

    [Fact]
    public void UsageCountsDependOnWhereSymbolsAreUsed()
    {
        SetInternal(DataDirectory + "/html/Internal");
        var sf = w.TextFromFiles.FeedIntoLexer(Filenames.FromText(Str.Literal(DataDirectory + "/html/other.ni")), null)!;
        var wn = Wordings.FirstWn(sf.TextRead);
        h.DocReferences.DocMarkUsed(Str.Literal("ph_say"), wn);
        h.DocReferences.DocMarkUsed(Str.Literal("ph_say"), -1);
        h.ExtensionIsStandard = file => file == sf ? true : null;
        h.DocReferences.DocMarkUsed(Str.Literal("ph_say"), wn);
        h.ExtensionIsStandard = file => file == sf ? false : null;
        h.DocReferences.DocMarkUsed(Str.Literal("ph_say"), wn);
        h.DocReferences.DocMarkUsed(Str.Literal("ph_say"), wn);
        var dr = h.DocReferences.NameToDr(Str.Literal("ph_say"))!;
        Assert.Equal((1, 2, 2), (dr.UsageCount, dr.SrUsageCount, dr.ExtUsageCount));
        Assert.Throws<InternalErrorException>(() => h.DocReferences.DocMarkUsed(Str.Literal("nosuch"), -1));
    }

    [Fact]
    public void FoundationHooksAreInstalled()
    {
        Assert.NotNull(f.Html.SourceLink);
        Assert.NotNull(f.Markdown.InformFlavoured.PasteTextNewStyle);
        var output = Str.New();
        f.Markdown.InformFlavoured.PasteTextNewStyle!(output, Str.Literal("a'b"));
        Assert.Equal("<a class=\"actionlink\" href=\"javascript:pasteCode('a[=0x0027=]b')\"><span class=\"actionbutton\">paste</span></a>&nbsp;",
            Encoding.UTF8.GetString(Streams.AsUtf8String(output)));
    }

    private void SetInternal(string path)
    {
        var p = Pathnames.FromText(Str.Literal(path));
        h.InternalPath = () => p;
    }

    private void Compare(string oracle)
    {
        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(DataDirectory, oracle)));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(o))
            .Replace(DataDirectory + "/", "")
            .Replace(RepositoryRoot.Replace('\\', '/') + "/", "../../../");
        var expectedLines = expected.Split('\n');
        var actualLines = actual.Split('\n');
        for (var i = 0; i < Math.Min(expectedLines.Length, actualLines.Length); i++)
            Assert.True(expectedLines[i] == actualLines[i], $"line {i + 1}:\nexpected <{expectedLines[i]}>\nactual   <{actualLines[i]}>");
        Assert.Equal(expected, actual);
    }

    private static string FindRepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "Quiddity.slnx")))
                return dir.FullName;
        throw new DirectoryNotFoundException("could not find the repository root (Quiddity.slnx)");
    }

    // ------------------------------------------------------------------------
    // The probe's helpers

    private static TextStream T(string s) => Str.NewFromWideString(s);

    private void P(string format, params ReadOnlySpan<object?> args) => f.WriteTo(o, format, args);

    private void Section(string name) => P("\n== %s\n", name);

    private void WideOrNone(WideText p)
    {
        if (!p.IsNull) P("%w", p);
        else P("(none)");
    }

    private void Installed(bool allPlatforms)
    {
        Section("installed");
        for (var ires = 1; ires <= 18; ires++)
            P("%d: %f\n", ires, h.InstalledFiles.Filename(ires));
        string[] platforms = ["macos", "windows", "linux", "", "unknown"];
        for (var p = 0; p < (allPlatforms ? 5 : 2); p++)
            for (var ires = 1; ires <= 18; ires++)
                P("%s %d: %f\n", platforms[p], ires, h.InstalledFiles.FilenameForPlatform(ires, T(platforms[p])));
        P("index: %f\n", h.InstalledFiles.IndexStructureFile(T("Standard.indext")));
    }

    private void Links(string symbol)
    {
        var s = T(symbol);
        P("%s: valid=%d\n", symbol, h.DocReferences.ValidateIfPossible(s) ? 1 : 0);
        if (!h.DocReferences.ValidateIfPossible(s)) return;
        P("link [");
        h.DocReferences.Link(o, s);
        P("]\n");
        P("fully [");
        h.DocReferences.FullyLink(o, s);
        P("]\n");
        for (var full = -1; full <= 1; full++)
        {
            P("to %d [", full);
            h.DocReferences.LinkTo(o, s, full);
            P("]\n");
        }
    }

    private void ProblemXref(string symbol)
    {
        P("problem %s [", symbol);
        h.DocReferences.ShowXrefInProblem(o, T(symbol));
        P("]\n");
    }

    private void Fragment(string symbol)
    {
        P("fragment %s [", symbol);
        h.DocReferences.DocFragment(o, T(symbol));
        P("]\n");
    }

    private void DumpRefs()
    {
        foreach (var dr in h.DocReferences.All)
        {
            P("ref %S -> %N (%d) chap=", dr.DocSymbol, dr.Section, dr.Section);
            WideOrNone(dr.ChapterReference);
            P(" sect=");
            WideOrNone(dr.SectionReference);
            P("\n");
        }
    }

    private void Localise(LocalisationDictionary d, string key) =>
        P("%s = [%S]\n", key, Localisation.Read(d, T(key)));

    private static void KeyFinder(TextStream line, TextFilePosition tfp, List<TextStream> keys)
    {
        var i = 0;
        while (Characters.IsWhitespace(Str.GetAt(line, i))) i++;
        if (Str.GetAt(line, i) != '%') return;
        var key = Str.New();
        for (i++; i < Str.Len(line) && Str.GetAt(line, i) != '='; i++)
            if (!Characters.IsWhitespace(Str.GetAt(line, i)))
                Streams.PutC(Str.GetAt(line, i), key);
        keys.Add(key);
    }

    // ------------------------------------------------------------------------

    private void Real(string indexFile)
    {
        Installed(true);

        Section("xrefs");
        foreach (var s in new[] { "ph_frontside", "PM_NoStartRoom", "nonexistent", "_", "WI_1_4", "pm_nostartroom", "HEADINGS" })
            Links(s);
        ProblemXref("PM_NoStartRoom");
        ProblemXref("PM_StartsOutsideRooms");
        ProblemXref("PM_EnigmaticThey");
        ProblemXref("PM_NoStartRoom");
        ProblemXref("nonexistent");
        Fragment("ph_frontside");
        h.DocReferences.LogStatistics();

        Section("localisation");
        var d = Localisation.New();
        var file = Filenames.FromText(T(indexFile));
        P("stocked: %d\n", h.Localisation.StockFromFile(file, d) ? 1 : 0);
        var keys = new List<TextStream>();
        TextFiles.Read(f, file, false, null, false, KeyFinder, null, keys);
        foreach (var key in keys)
        {
            P("%S: ", key);
            h.Localisation.WriteTTT(o, d, key, T("V1"), T("V2"), T("V3"));
            P("\n");
        }
    }

    private void Crafted(string data)
    {
        Installed(false);

        Section("xrefs");
        var docs = h.DocReferences;
        P("valid: %d %d %d %d\n", docs.ValidateIfPossible(T("ph_say")) ? 1 : 0,
            docs.ValidateIfPossible(T("lonely")) ? 1 : 0,
            docs.ValidateIfPossible(T("_")) ? 1 : 0,
            docs.ValidateIfPossible(T("ph_SAY")) ? 1 : 0);
        DumpRefs();
        Links("PH_First");
        Links("REF3");
        Links("MIXED_Case");
        Links("DUP");
        Links("_");
        ProblemXref("PH_First");
        ProblemXref("ph_say");
        ProblemXref("REF3");
        ProblemXref("DUP");
        ProblemXref("DUP");
        ProblemXref("DUP");
        ProblemXref("ph_late");
        foreach (var s in new[] { "ph_say", "ph_print", "REF3", "PH_First", "DUP", "ph_again", "ph_late" })
            Fragment(s);
        docs.LogStatistics();

        Section("symbols");
        P("loaded: %d\n", w.LoadPreform.Load(Filenames.FromText(T(RepositoryRoot.Replace('\\', '/') + "/upstream/src/inter/Syntax.preform")), null));
        string[] texts =
        [
            "say hello ( documented at ph_say )",
            "say -- documented at ph_print --",
            "( documented at x )",
            "say hello ( documented at two words )",
            "say hello",
            "say ( hello ) -- documented at y --",
        ];
        foreach (var text in texts)
        {
            var wd = w.Feeds.FeedText(T(text));
            var s = docs.PositionOfSymbol(ref wd);
            P("<%W> -> <%W> (%d, %d) remaining <%W>\n", w.Feeds.FeedText(T(text)), s,
                Wordings.FirstWn(s), Wordings.LastWn(s), wd);
        }

        Section("localisation");
        var d = Localisation.New();
        var loc = h.Localisation;
        foreach (var file in new[] { "loc0.txt", "loc1.txt", "loc2.txt", "missing.txt", "loc-eof.txt" })
            P("stock %s: %d\n", file, loc.StockFromFile(Filenames.FromText(T(data + "/" + file)), d) ? 1 : 0);
        foreach (var key in new[] { "Simple", "Multi", "Stars", "Bars", "Refs", "Spaced.Key", "Empty",
            "Empty2", "Override", "New", "Hash", "Numbers", "CR", "Uni", "NoEquals", "Last",
            "First", "Key", "Missing" })
            Localise(d, key);
        void Bracketed(Action write)
        {
            P("[");
            write();
            P("]\n");
        }
        Bracketed(() => loc.Roman(o, d, T("Simple")));
        Bracketed(() => loc.Bold(o, d, T("Simple")));
        Bracketed(() => loc.Italic(o, d, T("Multi")));
        Bracketed(() => loc.Roman(o, d, T("Stars")));
        Bracketed(() => loc.RomanT(o, d, T("Stars"), T("A")));
        Bracketed(() => loc.BoldT(o, d, T("Stars"), T("A")));
        Bracketed(() => loc.ItalicT(o, d, T("Stars"), T("A")));
        Bracketed(() => loc.RomanI(o, d, T("Stars"), 42));
        Bracketed(() => loc.RomanTT(o, d, T("Stars"), T("A"), T("B")));
        Bracketed(() => loc.BoldTT(o, d, T("Stars"), T("A"), T("B")));
        Bracketed(() => loc.ItalicTT(o, d, T("Stars"), T("A"), T("B")));
        Bracketed(() => loc.RomanII(o, d, T("Numbers"), 1, 2));
        Bracketed(() => loc.RomanTI(o, d, T("Numbers"), T("x"), 3));
        Bracketed(() => loc.RomanIT(o, d, T("Numbers"), 4, T("y")));
        Bracketed(() => loc.WriteTTT(o, d, T("Stars"), T("a"), T("b"), T("c")));
        Bracketed(() => loc.WriteITI(o, d, T("Numbers"), 5, T("z"), -6));
        Bracketed(() => loc.Roman(o, d, T("Bars")));
        Bracketed(() => loc.Roman(o, d, T("Refs")));
        Bracketed(() => loc.Roman(o, d, T("Missing")));
        Bracketed(() => loc.Roman(o, d, T("Uni")));
        Bracketed(() => loc.Roman(o, d, T("CR")));
        Bracketed(() => loc.Roman(o, d, T("Multi")));

        Section("paste");
        var paste = h.PasteButtons;
        var all = w.Feeds.FeedText(T(
            "The Kitchen is a room.\n\n\tIndented (with brackets) and \"quoted\" text.\n" +
            "Next line: {braces} it's <tag> & back\\slash, x .\n" +
            "\t\tDouble indent; then (- Constant X = 1; -) after.\n\n\n  Last."));
        P("words: %W\n", all);
        Bracketed(() => paste.PasteW(o, all));
        Bracketed(() => paste.PasteW(o, Wordings.New(Wordings.FirstWn(all) + 2, Wordings.FirstWn(all) + 9)));
        var special = T("tab\there \"q\" 'a' <b> & c\\d\nline");
        Streams.PutC(Characters.NewlineInString, special);
        Streams.PutC(0xE9, special);
        Bracketed(() => paste.PasteText(o, special));
        Bracketed(() => paste.PasteTextUsing(o, T("x"), T("<icon>")));
        Bracketed(() => paste.PasteTextUsing(o, T("x"), T("")));
        Bracketed(() => paste.PasteTextNewStyle(o, T("new style")));
        Bracketed(() => paste.PasteIdeograph(o));
        Bracketed(() => paste.Argument(o, -1, -1, null));
        Bracketed(() => paste.Argument(o, Wordings.FirstWn(all), Wordings.FirstWn(all) + 3, T("alt ")));
        var ab = Pathnames.FromText(T("a/b"));
        Bracketed(() => paste.OpenFile(o, ab, T("c.txt"), "border=0 src=x.png"));
        Bracketed(() => paste.OpenFile(o, ab, null, "src=y.png"));

        Section("source links");
        var sf = w.TextFromFiles.FeedIntoLexer(Filenames.FromText(T(data + "/Source/story.ni")), null)!;
        var sf2 = w.TextFromFiles.FeedIntoLexer(Filenames.FromText(T(data + "/other.ni")), null)!;
        int w1 = Wordings.FirstWn(sf.TextRead), w2 = Wordings.LastWn(sf.TextRead);
        var w3 = Wordings.FirstWn(sf2.TextRead);
        var links = h.SourceLinks;
        Bracketed(() => links.Link(o, w.Lexer.WordLocation(w1), true));
        Bracketed(() => links.Link(o, w.Lexer.WordLocation(w2), false));
        f.Html.SetLinkAbbreviationPath(Pathnames.FromText(T(data)));
        Bracketed(() => links.Link(o, w.Lexer.WordLocation(w1), true));
        Bracketed(() => links.Link(o, w.Lexer.WordLocation(w3), false));
        links.SetCase(T("b"));
        Bracketed(() => links.Link(o, w.Lexer.WordLocation(w2), true));
        Bracketed(() => links.Link(o, new SourceLocation(null, 3), true));
        links.SetCase(T(""));
        string[] refs = ["story.ni", "Source/story.ni", "other.ni", "nosuch.ni"];
        for (var i = 0; i < refs.Length; i++)
        {
            var r = Str.New();
            Streams.PutC('x', r);
            Streams.PutC(Quiddity.Foundation.Html.SourceRefChar, r);
            f.WriteTo(r, "ignored");
            Streams.PutC(Quiddity.Foundation.Html.SourceRefChar, r);
            f.WriteTo(r, "%s", refs[i]);
            Streams.PutC(Quiddity.Foundation.Html.SourceRefChar, r);
            f.WriteTo(r, "%d", 10 + i);
            Streams.PutC(Quiddity.Foundation.Html.SourceRefChar, r);
            f.WriteTo(r, "y");
            Bracketed(() =>
            {
                for (var j = 0; j < Str.Len(r); j++) f.Html.Put(o, Str.GetAt(r, j));
            });
        }

        Section("pages");
        h.InformPages.Header(o, T("Probe Title"), InstalledFiles.JavascriptForStandardPagesIres, null);
        h.InformPages.Footer(o);

        Section("bad reference");
        f.Errors.Issue(T("probe problem\n"), false);
        Bracketed(() => docs.Link(o, T("nosuch")));
        Bracketed(() => docs.DocFragment(o, T("nosuch")));
    }
}
