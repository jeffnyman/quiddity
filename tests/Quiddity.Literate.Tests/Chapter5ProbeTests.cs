using System.Text;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Literate;
using Quiddity.Words;

namespace Quiddity.Literate.Tests;

/// <summary>
/// Reproduces, call by call, the oracle probe <c>Data/chapter5-probe.c</c>, which exercises
/// the literate module's weaving helpers in the reference build of <c>inter</c> (which has
/// the foundation, literate and html modules): TeX made plain, Markdown rendered through the
/// hooks the literate module installs in foundation (syntax-coloured Inform code blocks
/// with paste buttons, other code blocks, maths, Inweb links and images), the extension
/// documentation of the Inform distribution and samples of Inform's own documentation, and
/// weave patterns with their asset rules. The transcripts (standard output and standard
/// error together) must be identical (<c>Data/chapter5-oracle.txt</c>), once the absolute
/// paths used here are replaced by the relative ones the probe used.
/// </summary>
public sealed class Chapter5ProbeTests
{
    private static readonly string DataDirectory =
        Path.Combine(GoldenMaster.RepositoryRoot, "tests", "Quiddity.Literate.Tests", "Data").Replace('\\', '/');

    private static readonly string UpstreamDirectory =
        Path.Combine(GoldenMaster.RepositoryRoot, "upstream").Replace('\\', '/');

    private const string ProbeUpstream = "../../../upstream/";

    private readonly FoundationModule f;
    private readonly LiterateModule lit;
    private readonly TextStream o;

    public Chapter5ProbeTests()
    {
        o = Streams.NewInMemory();
        f = new FoundationModule(o, o, new ToolIdentity("inter", "inter", "", "", ""));
        lit = new LiterateModule(f);
        var nts = new HtmlNonterminals();
        var w = new WordsModule(f, nts.Register);
        _ = new HtmlModule(f, w, nts);
    }

    [Fact]
    public void MatchesOracleTranscript()
    {
        f.SetPathToLPResources(Pathnames.FromText(Path_(ProbeUpstream + "Internal")));

        Section("tex");
        Tex("");
        Tex("x^2 + y^2");
        Tex("$x^2 + \\alpha \\leq \\beta$");
        Tex("$$a~b$$ c~d");
        Tex("{a \\over b}");
        Tex("1 + {a+{b} \\over {c}+d} - 2");
        Tex("\\sqrt{2} and {}^3\\sqrt{27} and \\sqrt{\\sqrt{x}}");
        Tex("{\\rm max} {\\it var} {\\bf no}");
        Tex("\\not\\exists x \\not\\forall y \\not\\in z \\not 3");
        Tex("\\Alpha\\Beta\\Gamma\\Delta\\Epsilon\\Zeta\\Eta\\Theta\\Iota\\Kappa\\Lambda\\Mu\\Nu\\Xi\\Omicron\\Pi\\Rho\\Varsigma\\Sigma\\Tau\\Upsilon\\Phi\\Chi\\Psi\\Omega");
        Tex("\\alpha\\beta\\gamma\\delta\\epsilon\\zeta\\eta\\theta\\iota\\kappa\\lambda\\mu\\nu\\xi\\omicron\\pi\\rho\\varsigma\\sigma\\tau\\upsilon\\phi\\chi\\psi\\omega");
        Tex("\\exists \\in \\forall \\cap \\emptyset \\subseteq \\land \\lor \\lnot \\sum \\prod");
        Tex("\\leq \\geq \\sim \\hbox \\left( \\right) \\Rightarrow \\Leftrightarrow \\to \\rightarrow \\longrightarrow \\leftarrow \\longleftarrow");
        Tex("\\lbrace \\mid \\rbrace \\cdot \\cdots \\dots \\times \\quad \\qquad \\TeX \\neq \\noteq \\ell \\log \\exp \\sin \\cos \\tan \\top");
        Tex("\\frac{1}{2} \\n \\t \\ \\123 \\x1 trailing \\");
        Tex("a \\over");
        Tex("\\over{x}");

        Section("markdown hooks");
        var md = f.Markdown;
        var ifm = md.InformFlavoured.Variation();
        RenderFile("chapter5/ifm.md", ifm, true);
        RenderFile("chapter5/inweb.md", md.Variations.InwebFlavouredMarkdown, true);
        RenderFile(ProbeUpstream + "Internal/Extensions/Graham Nelson/Basic Inform.i7xd/Documentation/Documentation.md", ifm, true);
        RenderFile(ProbeUpstream + "Internal/Extensions/Graham Nelson/English Language.i7xd/Documentation/Documentation.md", ifm, true);
        RenderFile(ProbeUpstream + "Internal/Extensions/Graham Nelson/Standard Rules.i7xd/Documentation/Documentation.md", ifm, true);
        RenderFile("chapter5/docs/The Recipe Book.md", ifm, false);
        RenderFile("chapter5/docs/HelloShanwick-G.md", ifm, true);
        RenderFile("chapter5/docs/examples.md", ifm, false);

        Patterns();

        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(DataDirectory, "chapter5-oracle.txt")));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(o))
            .Replace(UpstreamDirectory + "/", ProbeUpstream, StringComparison.Ordinal)
            .Replace(DataDirectory + "/", "", StringComparison.Ordinal);
        var expectedLines = expected.Split('\n');
        var actualLines = actual.Split('\n');
        for (var i = 0; i < Math.Min(expectedLines.Length, actualLines.Length); i++)
            Assert.True(expectedLines[i] == actualLines[i],
                $"line {i + 1} differs:\nexpected: {expectedLines[i]}\nactual:   {actualLines[i]}");
        Assert.Equal(expected, actual);
    }

    /// <summary>The installed hooks report what upstream would dereference as a null weave order.</summary>
    [Fact]
    public void HooksNeedingAWeaveOrderAreInternalErrors()
    {
        var md = f.Markdown;
        var inweb = md.Variations.InwebFlavouredMarkdown;
        var output = Str.New();
        Assert.Throws<InternalErrorException>(() =>
            md.RenderExtended(output, md.ParseExtended(Tx("```\ncode\n```\n"), inweb), inweb));
        Assert.Throws<InternalErrorException>(() =>
            md.RenderExtended(output, md.ParseExtended(Tx("![text as C](x.c)\n"), inweb), inweb));
        Assert.Throws<InternalErrorException>(() =>
            md.RenderExtended(output, md.ParseExtended(Tx("- (carousel)\n\n  Slide\n"), inweb), inweb));
        Assert.Throws<InternalErrorException>(() =>
            lit.HtmlWeaving.RenderMaths(output, new object(), Tx("x"), false, false));
    }

    private void P(string format, params ReadOnlySpan<object?> args) => f.WriteTo(o, format, args);

    private void Section(string name) => P("\n== %s\n", name);

    /// <summary>Text as the probe makes it, writing a C string with <c>%s</c>.</summary>
    private TextStream Tx(string s)
    {
        var text = Str.New();
        f.WriteTo(text, "%s", s);
        return text;
    }

    /// <summary>A path as the probe gives it, relative to the Data directory, made absolute here.</summary>
    private TextStream Path_(string relative) =>
        Tx(relative.StartsWith(ProbeUpstream, StringComparison.Ordinal)
            ? UpstreamDirectory + "/" + relative[ProbeUpstream.Length..]
            : DataDirectory + "/" + relative);

    private static uint FnvRange(TextStream t, int from, int to)
    {
        var h = 2166136261u;
        for (var i = from; i < to; i++)
        {
            h ^= Str.GetAt(t, i);
            h *= 16777619u;
        }
        return h;
    }

    private void PrintHashed(TextStream t)
    {
        int lines = 0, blockStart = 0, blockLines = 0, block = 0;
        for (var i = 0; i < Str.Len(t); i++)
            if (Str.GetAt(t, i) == '\n')
            {
                lines++;
                blockLines++;
                if (blockLines == 500)
                {
                    P("  block %d: %08x\n", block++, (int)FnvRange(t, blockStart, i + 1));
                    blockStart = i + 1;
                    blockLines = 0;
                }
            }
        if (blockStart < Str.Len(t))
            P("  block %d: %08x\n", block++, (int)FnvRange(t, blockStart, Str.Len(t)));
        P("  %d lines, %d characters\n", lines, Str.Len(t));
    }

    private void RenderFile(string path, MarkdownVariation v, bool inFull)
    {
        P("\n== %s\n", path);
        var file = Filenames.FromText(Path_(path));
        var text = Str.New();
        TextFiles.WriteFileContents(f, text, file);
        var md = f.Markdown.ParseExtended(text, v);
        var output = Str.New();
        f.Markdown.RenderExtended(output, md, v);
        if (inFull) P("%S", output);
        else PrintHashed(output);
    }

    private void Tex(string s)
    {
        var output = Str.New();
        lit.TeXUtilities.RemoveMathMode(output, Tx(s));
        P("tex <%s> -> <%S>\n", s, output);
    }

    private void DumpPattern(LsWeb w, LsPattern wp)
    {
        P("  pattern %S at %p", wp.PatternName, wp.PatternLocation);
        if (wp.BasedOnName is not null) P(" based on <%S>", wp.BasedOnName);
        P(" format=%s", wp.PatternFormat is not null ? "some" : "none");
        P(" html=%d", lit.Patterns.HtmlBased(w.Declaration, wp) ? 1 : 0);
        P("\n");
        P("   maths <%S> footnotes <%S> range <%S> ext <%S> modes %d %d pending %s\n",
            wp.MathematicsPlugin, wp.FootnotesPlugin, wp.DefaultRange, wp.InitialExtension,
            wp.AssetsMode ? 1 : 0, wp.CommandsMode ? 1 : 0, wp.PendingCommand is not null ? "open" : "none");
        P("   effective maths <%S>\n", lit.Patterns.GetMathematicsPlugin(w, wp));
        foreach (var plugin in wp.Plugins)
            P("   plugin <%S> #%d\n", plugin.PluginName, lit.Assets.Plugins.IndexOf(plugin));
        foreach (var t in wp.PostCommands) P("   command <%S>\n", t);
        foreach (var t in wp.BlockedTemplates) P("   blocked <%S>\n", t);
        foreach (var r in wp.AssetRules)
            P("   rule <%S> method %d pre <%S> post <%S> transform %d\n",
                r.AppliesTo, r.Method, r.Pre, r.Post, r.TransformNames ? 1 : 0);
        string[] files = ["x.js", "y.css", "z.png", "w.JPG", "v.html", "u.unknown", "noextension"];
        foreach (var file in files)
        {
            var a = lit.Assets.ApplicableRule(w.Declaration, wp, Filenames.FromText(Tx(file)));
            P("   %s: <%S> method %d\n", file, a.AppliesTo, a.Method);
        }
        var found = lit.Patterns.FindFileInSubdirectory(w, wp, Tx("Colouring"), Tx("Inform7-Colours.css"));
        if (found is not null) P("   colouring: %f\n", found);
        else P("   colouring: none\n");
        found = lit.Patterns.FindFileInSubdirectory(w, wp, Tx("Colouring"), Tx("Only-TeX.css"));
        if (found is not null) P("   tex colouring: %f\n", found);
        else P("   tex colouring: none\n");
    }

    private void Patterns()
    {
        Section("patterns");
        var m = lit.Patterns.ParseDirectory(Pathnames.FromText(Path_("chapter5/patterns")))!;
        P("miscellany at %p\n", m.AssociatedPath);
        var w = new LsWeb();
        foreach (var d in m.Declarations)
        {
            P("declaration <%S> type ", d.Name);
            Wcl.WriteType(f, o, d.DeclarationType);
            P(" file %f\n", d.AssociatedFile);
            foreach (var e in d.Errors)
                P("  error at %d: %S\n", e.Tfp.LineCount, e.Message);
            if (d.ObjectDeclared is LsPattern wp)
            {
                w.Declaration = d;
                DumpPattern(w, wp);
            }
        }
        Section("missing patterns directory");
        m = lit.Patterns.ParseDirectory(Pathnames.FromText(Path_("chapter5/no-such-directory")))!;
        P("declarations %d\n", m.Declarations.Count);
        Section("plugin names");
        string[] names = ["MathJax3", "none", "None", "two words", "", "x-y", "a_b"];
        foreach (var name in names)
        {
            var n = lit.Patterns.PluginName(Tx(name), null);
            if (n is not null) P("<%s> -> <%S>\n", name, n);
            else P("<%s> -> null\n", name);
        }
        Section("formats");
        P("HTML format %s\n", lit.WeavingFormats.FindByName(Tx("HTML")) is not null ? "found" : "none");
        Section("plugins");
        var i = 0;
        foreach (var wp in lit.Assets.Plugins) P("plugin #%d <%S>\n", i++, wp.PluginName);
    }
}
