using System.Text;
using Quiddity.Foundation;
using Quiddity.Literate;

namespace Quiddity.Literate.Tests;

/// <summary>
/// Reproduces, call by call, the oracle probe <c>Data/tangle-probe.c</c>, which tangles every
/// literate web of the Inform distribution as the Inform tools do (extensions as supervisor
/// does, kits as the pipeline's kit-loading stage does), crafted webs and code fragments in
/// several languages (with and without docket callbacks), enumerations, InC's line
/// rewriting, and syntax colouring of sample lines in every declared language, in the
/// reference build of <c>inter</c> (standard output and standard error together). The
/// transcripts must be identical (<c>Data/tangle-oracle.txt</c>), once the absolute paths
/// used here are replaced by the relative ones the probe used.
/// </summary>
public sealed class TangleProbeTests
{
    private static readonly string DataDirectory =
        Path.Combine(GoldenMaster.RepositoryRoot, "tests", "Quiddity.Literate.Tests", "Data").Replace('\\', '/');

    private static readonly string UpstreamDirectory =
        Path.Combine(GoldenMaster.RepositoryRoot, "upstream").Replace('\\', '/');

    private readonly FoundationModule f;
    private readonly LiterateModule lit;
    private readonly TextStream o;

    public TangleProbeTests()
    {
        o = Streams.NewInMemory();
        f = new FoundationModule(o, o, new ToolIdentity("inter", "inter", "", "", ""));
        lit = new LiterateModule(f);
    }

    [Fact]
    public void MatchesOracleTranscript()
    {
        f.SetPathToLPResources(Pathnames.FromText(Tx(UpstreamDirectory + "/Internal")));

        TanglePlain("tangle/perl.w");
        TanglePlain("webs/demo.py.md");
        TanglePlain("webs/plain.md");
        TanglePlain("webs/conv");
        TanglePlain("tangle/cweb");
        TangleWithDocket("tangle/i6web", "Inform 6");
        TangleWithDocket("webs/conv", "Inform 6");

        TangleFragment("Global x = 1;\n{-call:Foo}{-!skip}(+ the player +)\n[ R; print \"[[Title]]\"; ];", 12, "Inform 6");
        TangleFragment("@d NOT_A_DEF 1\nz = \"open string;", 40, "Inform 6");
        TangleFragment("{-a:b:c}{-}{-no close", 1, "Inform 6");
        TangleFragment("(+ unfinished", 2, "Inform 6");
        TangleFragment("(not plus) {literal} ( + spaced + )", 3, "Inform 6");
        TangleFragmentPlain("Global y;\n{-call:Foo} (+ x +)", 5, "Inform 6");
        TangleFragmentPlain("x = 1;\n/* never closed", 6, "C");

        IncDirect();

        TangleExtension("Internal/Extensions/Graham Nelson/Basic Inform.i7xd/Source/Contents.w");
        TangleExtension("Internal/Extensions/Graham Nelson/Standard Rules.i7xd/Source/Contents.w");
        TangleKit("Internal/Extensions/Graham Nelson/Basic Inform.i7xd/Materials/Inter/Architecture16Kit");
        TangleKit("Internal/Extensions/Graham Nelson/Basic Inform.i7xd/Materials/Inter/Architecture32Kit");
        TangleKit("Internal/Extensions/Graham Nelson/Basic Inform.i7xd/Materials/Inter/BasicInformKit");
        TangleKit("Internal/Extensions/Graham Nelson/English Language.i7xd/Materials/Inter/EnglishLanguageKit");
        TangleKit("Internal/Extensions/Graham Nelson/Standard Rules.i7xd/Materials/Inter/CommandParserKit");
        TangleKit("Internal/Extensions/Graham Nelson/Standard Rules.i7xd/Materials/Inter/DialogueKit");
        TangleKit("Internal/Extensions/Graham Nelson/Standard Rules.i7xd/Materials/Inter/WorldModelKit");

        var e = LoadWeb("tangle/i6web", "Inform 6");
        Enumerations(e!);
        TangleWithDocket("tangle/i6web", "Inform 6");

        Classnames();
        foreach (var name in LanguageNames) PaintLanguage(name);

        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(DataDirectory, "tangle-oracle.txt")));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(o))
            .Replace(UpstreamDirectory + "/", "", StringComparison.Ordinal)
            .Replace(DataDirectory + "/", "", StringComparison.Ordinal);
        var expectedLines = expected.Split('\n');
        var actualLines = actual.Split('\n');
        for (var i = 0; i < Math.Min(expectedLines.Length, actualLines.Length); i++)
            Assert.True(expectedLines[i] == actualLines[i],
                $"line {i + 1}:\nexpected <{expectedLines[i]}>\nactual   <{actualLines[i]}>");
        Assert.Equal(expected, actual);
    }

    private void P(string format, params ReadOnlySpan<object?> args) => f.WriteTo(o, format, args);

    private TextStream Tx(string s)
    {
        var text = Str.New();
        f.WriteTo(text, "%s", s);
        return text;
    }

    private TextStream Path_(string relative) =>
        Tx(relative.StartsWith("Internal", StringComparison.Ordinal)
            ? UpstreamDirectory + "/" + relative
            : DataDirectory + "/" + relative);

    private static uint FnvText(TextStream t)
    {
        var h = 2166136261u;
        for (var i = 0; i < Str.Len(t); i++)
        {
            h ^= Str.GetAt(t, i);
            h = unchecked(h * 16777619u);
        }
        return h;
    }

    private static int CountLines(TextStream t)
    {
        var n = 0;
        for (var i = 0; i < Str.Len(t); i++) if (Str.GetAt(t, i) == '\n') n++;
        return n;
    }

    /// <summary>The tangled text with the absolute paths used here made relative, as the probe's are.</summary>
    private TextStream Normalise(TextStream t)
    {
        var text = Encoding.UTF8.GetString(Streams.AsUtf8String(t))
            .Replace(UpstreamDirectory + "/", "", StringComparison.Ordinal)
            .Replace(DataDirectory + "/", "", StringComparison.Ordinal);
        var n = Str.New();
        foreach (var r in text.EnumerateRunes()) Streams.PutC((uint)r.Value, n);
        return n;
    }

    private void Summarise(TextStream tangled)
    {
        var t = Normalise(tangled);
        var n = CountLines(t);
        P("length=%d lines=%d hash=%08x\n", Str.Len(t), n, FnvText(t));
        int line = 0, start = 0;
        for (var i = 0; i < Str.Len(t); i++)
        {
            if (Str.GetAt(t, i) == '\n')
            {
                if ((line < 30) || (line >= n - 10))
                {
                    P("%04d|", line);
                    for (var j = start; j < i; j++) Streams.PutC(Str.GetAt(t, j), o);
                    P("\n");
                }
                line++;
                start = i + 1;
            }
        }
        if (start < Str.Len(t))
        {
            P("tail|");
            for (var j = start; j < Str.Len(t); j++) Streams.PutC(Str.GetAt(t, j), o);
            P("\n");
        }
    }

    private void Show(TextStream tangled)
    {
        var t = Normalise(tangled);
        P("length=%d lines=%d hash=%08x\n", Str.Len(t), CountLines(t), FnvText(t));
        P("%S", t);
        P("<<end>>\n");
    }

    // ------------------------------------------------------------------------
    // Docket callbacks, standing in for the pipeline's

    private TangleDocket ProbeDocket() => lit.Tangler.NewDocket(
        (output, command, argument, d) => f.WriteTo(output, "<<command '%S' '%S'>>", command, argument),
        (material, d) => P("bplus '%S'\n", material),
        (output, d) =>
        {
            f.WriteTo(output, "<<at %d", d.At.LineCount);
            if (d.At.TextFileFilename is not null) f.WriteTo(output, " %/f", d.At.TextFileFilename);
            f.WriteTo(output, ">>");
        },
        ErrorCallback,
        null);

    private void ErrorCallback(TextFilePosition tfp, string format, TextStream message)
    {
        P("tangle callback at line %d: ", tfp.LineCount);
        P(format, message);
        P("\n");
    }

    // ------------------------------------------------------------------------
    // Tangling as the Inform tools do

    private void TangleExtension(string path)
    {
        P("== extension %s\n", path);
        var d = lit.Wcl.ReadWebOrHalt(null, Filenames.FromText(Path_(path)), null);
        var w = WebStructure.FromDeclaration(d)!;
        WebStructure.SetLanguage(w, lit.Languages.Find(w, Tx("Inform 7"))!);
        lit.WebStructure.ReadWebSource(w, false, false);
        var t = Str.New();
        if (Str.Len(Bibliographic.GetDatum(w, Tx("Version"))) > 0)
            f.WriteTo(t, "%S of %S by %S begins here.\n\n", Bibliographic.GetDatum(w, Tx("Version")),
                Bibliographic.GetDatum(w, Tx("Title")), Bibliographic.GetDatum(w, Tx("Author")));
        else
            f.WriteTo(t, "%S by %S begins here.\n\n", Bibliographic.GetDatum(w, Tx("Title")),
                Bibliographic.GetDatum(w, Tx("Author")));
        if (Str.Len(Bibliographic.GetDatum(w, Tx("Purpose"))) > 0)
            f.WriteTo(t, "\"%S\"\n\n", Bibliographic.GetDatum(w, Tx("Purpose")));
        lit.Tangler.TangleWeb(t, w, null, TangleTargets.PrimaryTarget(w));
        f.WriteTo(t, "\n%S ends here.\n\n", Bibliographic.GetDatum(w, Tx("Title")));
        Summarise(t);
    }

    private void TangleKit(string path)
    {
        P("== kit %s\n", path);
        var docket = ProbeDocket();
        var t = Str.New();
        lit.Tangler.TangleWebDirectoryWithDocket(t, docket, Pathnames.FromText(Path_(path)),
            lit.Languages.FindWithoutContext(Tx("Inform 6"))!);
        Summarise(t);
    }

    private LsWeb? LoadWeb(string path, string? language)
    {
        var t = Path_(path);
        Filename? file = Filenames.FromText(t);
        Pathname? p = null;
        if (TextFiles.Exists(lit.Foundation, file) == false)
        {
            p = Pathnames.FromText(t);
            file = null;
        }
        var d = lit.Wcl.ReadWeb(p, file);
        if (d is null)
        {
            P("(unreadable)\n");
            return null;
        }
        var w = WebStructure.FromDeclaration(d)!;
        if (language is not null) WebStructure.SetLanguage(w, lit.Languages.Find(w, Tx(language))!);
        lit.WebStructure.ReadWebSource(w, false, false);
        return w;
    }

    private void TanglePlain(string path)
    {
        P("== web %s\n", path);
        var w = LoadWeb(path, null);
        if (w is null) return;
        var t = Str.New();
        lit.Tangler.TangleWeb(t, w, null, TangleTargets.PrimaryTarget(w));
        Show(t);
    }

    private void TangleWithDocket(string path, string language)
    {
        P("== web with docket %s\n", path);
        var docket = ProbeDocket();
        var t = Str.New();
        lit.Tangler.TangleWebDirectoryWithDocket(t, docket, Pathnames.FromText(Path_(path)),
            lit.Languages.FindWithoutContext(Tx(language))!);
        Show(t);
    }

    private void TangleFragment(string code, int line, string language)
    {
        P("== fragment at %d in %s\n", line, language);
        var docket = ProbeDocket();
        var t = Str.New();
        lit.Tangler.TangleCodeWithDocket(t, docket, Tx(code), TextFiles.At(null, line),
            lit.Languages.FindWithoutContext(Tx(language)));
        Show(t);
    }

    private void TangleFragmentPlain(string code, int line, string language)
    {
        P("== plain fragment at %d in %s\n", line, language);
        var docket = lit.Tangler.NewDocket(null, null, null, ErrorCallback, null);
        var t = Str.New();
        lit.Tangler.TangleCodeWithDocket(t, docket, Tx(code), TextFiles.At(null, line),
            lit.Languages.FindWithoutContext(Tx(language)));
        Show(t);
    }

    // ------------------------------------------------------------------------
    // Enumerations, defined directly against a real line of a web

    private void Enumerations(LsWeb w)
    {
        P("== enumerations\n");
        var s = w.Chapters[0].Sections[0];
        var l = s.LiterateSource.FirstPar!.FirstChunk!.FirstLine;
        string[][] defs =
        [
            ["HARRY_ST", "0"], ["NEVILLE_ST", ""], ["ANGELINA_ST", ""],
            ["RED_COL", "-5"], ["GREEN_COL", ""],
            ["FIRST_K", "BASE_VALUE"], ["SECOND_K", ""],
            ["LONG_NUM", "12345678"], ["NEXT_NUM", ""],
            ["UNKNOWN_FAM", ""], ["HARRY_ST", "3"], ["NOUNDERSCORE", "1"], ["BOGUS2", ""],
        ];
        foreach (var def in defs)
        {
            var t = Str.New();
            lit.Enumerations.Define(t, Tx(def[0]), Tx(def[1]), l, s);
            P("%s from <%s> -> <%S>\n", def[0], def[1], t);
        }
        foreach (var es in lit.Enumerations.All)
            P("set %S stub=<%S> first=%d next=%d\n", es.Postfix, es.Stub, es.FirstValue, es.NextFreeValue);
    }

    // ------------------------------------------------------------------------
    // InC, called directly

    private void IncDirect()
    {
        P("== InC\n");
        string[] lines =
        [
            "Foo::bar(x) + Text::Parsing::get_next(y)",
            "x = <k-kind>(W); <<r>> + <<rp>> + <<unknown>>",
            "==> { R[1], - }",
            "==> { pass 2 }",
            "==> { fail }",
            "==> { fail production }",
            "==> { advance 3 }",
            "==> { lookahead }",
            "==> { - , RP[1], <<rp>> = 3 }",
            "==> { only }",
            "==> { a(b, c), d }",
            "==> { a, b, <<nope>> = 1 }",
            "==> { (unbalanced, x }",
            "printf(\"A::b\"); a::B 1::x",
        ];
        foreach (var line in lines)
        {
            var t = Str.New();
            lit.InCSupport.TangleLineInner(t, null, null, Tx(line));
            P("<%s> -> <%S>\n", line, t);
        }
        string[] literals =
        [
            "text_stream *T = I\"quartz\";",
            "x(I\"a\", I\"b\"); \"I\\\"no\\\"\" I\"open",
            "c = '\"'; I\"after\"",
        ];
        foreach (var literal in literals)
        {
            var t = Tx(literal);
            lit.InCSupport.DetectILiterals(t);
            P("<%s> -> <%S>\n", literal, t);
        }
        var formula = Str.New();
        lit.InCSupport.ExpandFormula(formula, null, null, Tx("WR[1] + x"), null);
        P("formula -> <%S>\n", formula);
    }

    // ------------------------------------------------------------------------
    // The painter

    private static readonly string[] Samples =
    [
        "int x = 0x1F + 0b101 - -3.5e-2; // comment",
        "printf(\"str \\\"q\\\" %d\", 'c'); /* multi",
        "still */ return Foo::bar(x->y, z.w);",
        "[ Main; print \"hi\"; ! I6 comment",
        "Say \"Hello [name].\" (A) -- I7 [comment]",
        "<k-kind> ::= {- foo:bar} (+ x +)",
        "def f(a): return a  # py",
        "$$101 $FF -12 3.14 1e5 0777 007 9x",
        "\tif (a) { b; } else { c; }",
        "",
        "   // whole comment",
        "Constant X = 3; Array A --> 10;",
        "!! double",
        "\"unterminated string",
        "x' 'y",
    ];

    private static readonly string[] LanguageNames =
    [
        "ACME", "Blurb", "BoxArt", "C", "C++", "ConsoleText", "Delia", "Extracts", "InC",
        "Inform 6", "Inform 7", "Inter Pipeline", "Inter", "Inweb", "None", "PainterOutput",
        "Perl", "Python", "Pascal", "Preform", "REPL",
    ];

    private void PaintLanguage(string name)
    {
        var pl = lit.Languages.FindWithoutContext(Tx(name));
        P("== paint %s\n", name);
        if (pl is null)
        {
            P("(no such language)\n");
            return;
        }
        foreach (var cc in pl.CustomColours)
            P("custom %S value=%c like=%c class=<%S>\n", cc.Name, cc.Value, cc.LikeThis, Painter.ColourClassname(pl, cc.Value));
        Painter.ResetSyntaxColouring(lit.PainterState, pl);
        foreach (var sample in Samples)
        {
            var line = Tx(sample);
            var colouring = Str.New();
            Painter.SyntaxColour(lit.PainterState, pl, null, line, colouring, false, true);
            P("a <%S>\n  <%S>\n", line, colouring);
        }
        foreach (var sample in Samples)
        {
            Painter.ResetSyntaxColouring(lit.PainterState, pl);
            var line = Tx(sample);
            var colouring = Str.New();
            for (var j = 0; j < Str.Len(line); j++) Streams.PutC(Painter.PlainColour, colouring);
            Painter.SyntaxColour(lit.PainterState, pl, pl.BuiltInKeywords, line, colouring, true, false);
            P("b <%S>\n  <%S>\n", line, colouring);
            var before = Str.New();
            var within = Str.New();
            if (LanguageMethods.ParseComment(pl, line, before, within))
                P("  comment <%S> <%S>\n", before, within);
        }
    }

    private void Classnames()
    {
        P("== classnames\n");
        const string colours = "dfreicnspxt!\n_ Z";
        foreach (var c in colours)
            P("%d <%S>\n", (int)c, Painter.ColourClassname(null, c));
    }
}
