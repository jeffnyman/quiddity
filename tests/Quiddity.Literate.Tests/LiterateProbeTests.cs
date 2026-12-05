using System.Text;
using Quiddity.Foundation;
using Quiddity.Literate;

namespace Quiddity.Literate.Tests;

/// <summary>
/// Reproduces, call by call, the oracle probe <c>Data/literate-probe.c</c>, which reads the
/// literate-programming resources of the Inform distribution (languages, notations,
/// conventions), WCL files with errors, crafted webs in every notation, a colony, and every
/// literate web in the distribution, in the reference build of <c>inter</c> (standard output
/// and standard error together). The transcripts must be identical
/// (<c>Data/literate-oracle.txt</c>), once the absolute paths used here are replaced by the
/// relative ones the probe used.
/// </summary>
public sealed class LiterateProbeTests
{
    private static readonly string DataDirectory =
        Path.Combine(GoldenMaster.RepositoryRoot, "tests", "Quiddity.Literate.Tests", "Data").Replace('\\', '/');

    private static readonly string UpstreamDirectory =
        Path.Combine(GoldenMaster.RepositoryRoot, "upstream").Replace('\\', '/');

    private readonly FoundationModule f;
    private readonly LiterateModule lit;
    private readonly TextStream o;

    public LiterateProbeTests()
    {
        o = Streams.NewInMemory();
        f = new FoundationModule(o, o, new ToolIdentity("inter", "inter", "", "", ""));
        lit = new LiterateModule(f);
    }

    [Fact]
    public void MatchesOracleTranscript()
    {
        f.SetPathToLPResources(Pathnames.FromText(Tx(UpstreamDirectory + "/Internal")));

        P("== resources\n");
        var g = lit.Wcl.GlobalResources();
        DumpDeclaration(o, g, 0);
        DumpObjects(o, g);
        P("default notation %S embedded %S\n", lit.WebNotation.Default(false).Name, lit.WebNotation.Default(true).Name);
        Rewrites();

        ReadWcl("webs/errors/indent.inweb");
        ReadWcl("webs/errors/unclosed.inweb");
        ReadWcl("webs/errors/nesting.inweb");
        ReadWcl("webs/errors/outside.inweb");
        ReadWcl("webs/errors/notation.inweb");
        ReadWcl("webs/errors/language.inweb");
        ReadWcl("webs/errors/conventions.inweb");

        var classic = ReadWeb("webs/classic.w", false, false);
        Bibliographic(classic!);
        ReadWeb("webs/demo.py.md", false, false);
        ReadWeb("webs/plain.md", false, false);
        var multi = ReadWeb("webs/multi", false, false);
        var conv = ReadWeb("webs/conv", false, false);
        Bibliographic(conv!);
        Colonies(multi!);
        Fragments();

        ReadWeb("Internal/Extensions/Graham Nelson/Basic Inform.i7xd/Source/Contents.w", true, true);
        ReadWeb("Internal/Extensions/Graham Nelson/Standard Rules.i7xd/Source/Contents.w", true, true);
        ReadWeb("Internal/Extensions/Graham Nelson/Basic Inform.i7xd/Materials/Inter/Architecture16Kit", false, false);
        ReadWeb("Internal/Extensions/Graham Nelson/Basic Inform.i7xd/Materials/Inter/Architecture32Kit", false, true);
        ReadWeb("Internal/Extensions/Graham Nelson/Basic Inform.i7xd/Materials/Inter/BasicInformKit", false, true);
        ReadWeb("Internal/Extensions/Graham Nelson/English Language.i7xd/Materials/Inter/EnglishLanguageKit", false, true);
        ReadWeb("Internal/Extensions/Graham Nelson/Standard Rules.i7xd/Materials/Inter/CommandParserKit", false, true);
        ReadWeb("Internal/Extensions/Graham Nelson/Standard Rules.i7xd/Materials/Inter/DialogueKit", false, true);
        ReadWeb("Internal/Extensions/Graham Nelson/Standard Rules.i7xd/Materials/Inter/WorldModelKit", false, true);

        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(DataDirectory, "literate-oracle.txt")));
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

    private void W(TextStream? output, string format, params ReadOnlySpan<object?> args) => f.WriteTo(output, format, args);

    /// <summary>Text as the probe makes it, writing a C string with <c>%s</c>.</summary>
    private TextStream Tx(string s)
    {
        var text = Str.New();
        f.WriteTo(text, "%s", s);
        return text;
    }

    /// <summary>A path as the probe gives it, relative to its working directory, made absolute here.</summary>
    private TextStream Path_(string relative) =>
        Tx(relative.StartsWith("Internal", StringComparison.Ordinal)
            ? UpstreamDirectory + "/" + relative
            : DataDirectory + "/" + relative);

    // ------------------------------------------------------------------------
    // Hashing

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

    // ------------------------------------------------------------------------
    // Dumping

    private void DumpText(TextStream? output, string label, TextStream? t)
    {
        if (t is null) W(output, " %s=null", label);
        else W(output, " %s<%S>", label, t);
    }

    private void DumpClass(TextStream? output, LsClass c)
    {
        W(output, "[%d/%d b=%x w=%d f=%d", c.Major, c.Minor, c.OptionsBitmap, c.WhitespaceNature, c.FollowsTitle);
        DumpText(output, "1", c.Operand1);
        DumpText(output, "2", c.Operand2);
        DumpText(output, "3", c.Operand3);
        DumpText(output, "4", c.Operand4);
        if (c.TagList is not null)
            foreach (var t in c.TagList) W(output, " #%S", t);
        W(output, "]");
    }

    private void DumpLanguageName(TextStream? output, string label, ProgrammingLanguage? pl)
    {
        if (pl is not null) W(output, " %s=%S", label, pl.LanguageName);
        else W(output, " %s=none", label);
    }

    private void DumpLine(TextStream? output, LsLine l)
    {
        W(output, "      L%d <%S> ", l.Origin.LineCount, l.Text);
        DumpClass(output, l.Classification);
        if (l.FootnoteText is not null) W(output, " fn=%d", l.FootnoteText.FootnoteTextNumber);
        if (l.SuppressTangling) W(output, " suppressed");
        if (l.IndexMarks is not null) W(output, " marks=%d", l.IndexMarks.Count);
        if (l.OwningChunk is null) W(output, " unowned");
        W(output, "\n");
    }

    private void DumpExcerpt(TextStream? output, LsCodeExcerpt? ex)
    {
        if (ex is null) return;
        foreach (var hs in ex.SpliceList)
        {
            W(output, "      splice %d", hs.Type);
            DumpText(output, "t0", hs.Texts[0]);
            DumpText(output, "t1", hs.Texts[1]);
            DumpText(output, "t2", hs.Texts[2]);
            if (hs.Expansion is not null) DumpText(output, "exp", hs.Expansion.HolonName);
            if (hs.Line is not null) W(output, " L%d", hs.Line.Origin.LineCount);
            W(output, "\n");
        }
    }

    private void DumpHolon(TextStream? output, LsHolon h)
    {
        W(output, "    holon");
        DumpText(output, "name", h.HolonName);
        W(output, " main=%d webwide=%d top=%d early=%d/%d late=%d/%d addendum=%d file=%d",
            h.MainHolon, h.Webwide, h.TopLevel, h.PlacedVeryEarly, h.PlacedEarly,
            h.PlacedLate, h.PlacedVeryLate, h.Addendum, h.FileForm);
        if (h.AddendumTo is not null) DumpText(output, "to", h.AddendumTo.HolonName);
        DumpText(output, "path", h.FilePath);
        DumpLanguageName(output, "lang", h.HolonLanguage);
        W(output, " addenda=%d par=%S", h.Addenda.Count, h.CorrespondingChunk.Owner.ParagraphNumber);
        foreach (var hu in h.HolonUsages)
            W(output, " used(%S x%d)", hu.UsedInParagraph.ParagraphNumber, hu.Multiplicity);
        W(output, "\n");
    }

    private void DumpNamespace(TextStream? output, LsHolonNamespace ns)
    {
        W(output, "  namespace main=%d holons=%d\n", ns.ContainsMain, ns.Holons.Count);
        foreach (var h in ns.Holons) DumpHolon(output, h);
        foreach (var un in ns.UnabbreviatedNames) W(output, "    un <%S>\n", un);
    }

    private void DumpUnit(TextStream? output, LsUnit lsu)
    {
        W(output, "  unit read=%d notation=%S", lsu.LinesRead, lsu.UnitNotation.Name);
        DumpLanguageName(output, "lang", lsu.Language);
        W(output, "\n  heading ");
        DumpClass(output, lsu.Heading);
        W(output, "\n  purpose ");
        DumpClass(output, lsu.Purpose);
        W(output, "\n");
        for (var par = lsu.FirstPar; par is not null; par = par.NextPar)
        {
            W(output, "  par %S id=%d", par.ParagraphNumber, par.AllocationId);
            if (par.ParentParagraph is not null) W(output, " parent=%S", par.ParentParagraph.ParagraphNumber);
            W(output, " titling ");
            DumpClass(output, par.Titling);
            if (par.Holon is not null) DumpText(output, "holon", par.Holon.HolonName);
            if (par.Taggings is not null)
                foreach (var pt in par.Taggings) W(output, " tag<%S:%S>", pt.TheTag, pt.Caption);
            W(output, " fns=%d\n", par.FootnoteCount);
            if (par.Footnotes is not null)
                foreach (var fn in par.Footnotes)
                    W(output, "    footnote cue=%d text=%d <%S>\n", fn.FootnoteCueNumber, fn.FootnoteTextNumber, fn.CueText);
            for (var ch = par.FirstChunk; ch is not null; ch = ch.NextChunk)
            {
                W(output, "    chunk %d ", ch.ChunkType);
                DumpClass(output, ch.Metadata);
                if (ch.OnsetLine is not null) W(output, " onset=L%d", ch.OnsetLine.Origin.LineCount);
                if (ch.Holon is not null) DumpText(output, "holon", ch.Holon.HolonName);
                if (ch.Plainer) W(output, " plainer");
                if (ch.Hyperlinked) W(output, " hyperlinked");
                DumpText(output, "to", ch.ExtractTo);
                DumpLanguageName(output, "xlang", ch.ExtractLanguage);
                DumpText(output, "sym", ch.SymbolDefined);
                DumpText(output, "val", ch.SymbolValue);
                if (ch.CarouselCaptionPosition != 0) W(output, " carousel=%d", ch.CarouselCaptionPosition);
                W(output, "\n");
                for (var l = ch.FirstLine; l is not null; l = l.NextLine) DumpLine(output, l);
                DumpExcerpt(output, ch.CodeExcerpt);
            }
        }
        DumpNamespace(output, lsu.LocalHolonNamespace);
        foreach (var error in lsu.Errors)
        {
            W(output, "  ");
            lit.WebErrors.Write(output, error);
            W(output, " issued=%d\n", error.IssuedAlready);
        }
    }

    private void DumpSection(TextStream? output, LsSection s)
    {
        W(output, " section <%S> range=%S", s.SectTitle, WebRanges.Of(s));
        DumpText(output, "tag", s.TagName);
        DumpText(output, "claimed", s.SectClaimedLocation);
        if (s.SourceFileForSection is not null) W(output, " file=%S", Filenames.GetLeafname(s.SourceFileForSection));
        W(output, " part=%d skip=%d-%d extent=%d indep=%d", s.PartitionNumber, s.SkipFrom, s.SkipTo,
            s.SectExtent, s.IsIndependentTarget);
        DumpLanguageName(output, "lang", s.SectLanguage);
        DumpText(output, "langname", s.SectLanguageName);
        DumpText(output, "titling", s.TitlingLineToInsert);
        W(output, "\n");
    }

    private void DumpWeb(TextStream? output, LsWeb w, bool hashed)
    {
        W(output, "web chaptered=%d page=%d", w.Chaptered, w.IsPage);
        if (w.SingleFile is not null) W(output, " single=%S", Filenames.GetLeafname(w.SingleFile));
        if (w.ContentsFilename is not null) W(output, " contents=%S", Filenames.GetLeafname(w.ContentsFilename));
        W(output, " notation=%S", w.WebNotation is not null ? w.WebNotation.Name : Tx("none"));
        DumpLanguageName(output, "lang", w.WebLanguage);
        W(output, " version=%v", w.VersionNumber);
        W(output, " defs=%d classes=%d marks=%d\n", w.DefinitionsChunk is not null ? 1 : 0,
            w.ClassesChunk is not null ? 1 : 0, w.Index.AllMarks.Count);
        foreach (var bd in w.BibliographicData)
            W(output, " datum <%S>=<%S> %d%d%d%d%s\n", bd.Key, bd.Value, bd.DeclarationPermitted,
                bd.DeclarationMandatory, bd.OnOrOff, bd.DefaultSettingOnly, bd.Alias is not null ? " alias" : "");
        foreach (var conv in w.Conventions) W(output, " conventions level %d\n", conv.Level);
        foreach (var hf in w.HeaderFilenames) W(output, " header %S\n", Filenames.GetLeafname(hf));
        W(output, " module %S deps=%d\n", w.MainModule.ModuleName, w.MainModule.Dependencies.Count);
        foreach (var m in w.MainModule.Dependencies)
            W(output, " dependency %S chapters=%d\n", m.ModuleName, m.Chapters.Count);
        foreach (var c in w.Chapters)
        {
            W(output, "chapter %S <%S> <%S> <%S> rubric<%S> imported=%d module=%S", c.ChRange,
                c.ChTitle, c.ChBasicTitle, c.ChDecoratedTitle, c.Rubric, c.Imported,
                c.OwningModule is not null ? c.OwningModule.ModuleName : Tx("none"));
            DumpLanguageName(output, "lang", c.ChLanguage);
            DumpText(output, "langname", c.ChLanguageName);
            W(output, "\n");
            foreach (var s in c.Sections)
            {
                DumpSection(output, s);
                if (s.LiterateSource is not null)
                {
                    var buffer = Str.New();
                    DumpUnit(buffer, s.LiterateSource);
                    if (hashed) W(output, "  lines=%d hash=%08x\n", CountLines(buffer), FnvText(buffer));
                    else W(output, "%S", buffer);
                }
            }
        }
        DumpNamespace(output, w.GlobalHolonNamespace);
    }

    private void DumpDeclaration(TextStream? output, WclDeclaration d, int depth)
    {
        for (var i = 0; i < depth; i++) W(output, "  ");
        W(output, "decl ");
        Wcl.WriteType(f, output, d.DeclarationType);
        W(output, " <%S> mod=%d inbuilt=%d lines=%d surplus=%d errors=%d at=%d body=%d close=%d\n",
            d.Name, d.Modifier, d.Inbuilt, d.DeclarationLines.Count, d.SurplusLines.Count, d.Errors.Count,
            d.DeclarationPosition.LineCount, d.BodyPosition.LineCount, d.ClosureColumn);
        foreach (var e in d.Errors)
        {
            for (var i = 0; i < depth; i++) W(output, "  ");
            W(output, "  error L%d: %S\n", e.Tfp.LineCount, e.Message);
        }
        foreach (var x in d.Declarations) DumpDeclaration(output, x, depth + 1);
    }

    private void DumpRegexpSet(TextStream? output, string label, PlRegexpSet? rs)
    {
        for (; rs is not null; rs = rs.Alternate)
            if (rs.Expression[0] != 0) W(output, " %s/%S/", label, Tx(rs.Pattern));
    }

    private void DumpBlock(TextStream? output, ColouringLanguageBlock block, int depth)
    {
        for (var i = 0; i < depth; i++) W(output, "  ");
        W(output, "block run=%d", block.Run);
        DumpText(output, "instance", block.RunInstance);
        DumpText(output, "chars", block.CharSet);
        DumpRegexpSet(output, "re", block.MatchRegexpText);
        W(output, "\n");
        foreach (var rule in block.Rules)
        {
            for (var i = 0; i < depth; i++) W(output, "  ");
            W(output, " rule sense=%d colour=%d kw=%d prefix=%d n=%d/%d set=%d setp=%d debug=%d",
                rule.Sense, rule.MatchColour, rule.MatchKeywordOfColour, rule.MatchPrefix,
                rule.Number, rule.NumberOf, rule.SetToColour, rule.SetPrefixToColour, rule.Debug);
            DumpText(output, "text", rule.MatchText);
            DumpRegexpSet(output, "re", rule.MatchRegexpText);
            W(output, "\n");
            if (rule.ExecuteBlock is not null) DumpBlock(output, rule.ExecuteBlock, depth + 1);
        }
    }

    private void DumpLanguage(TextStream? output, ProgrammingLanguage pl)
    {
        W(output, "language <%S>", pl.LanguageName);
        DumpText(output, "details", pl.LanguageDetails);
        foreach (var ext in pl.RecognisedFilenameExtensions) W(output, " ext<%S>", ext);
        W(output, " ns=%d clike=%d indent=%d\n", pl.SupportsNamespaces, pl.CLike, pl.IndentHolonExpansion);
        DumpText(output, "lc", pl.LineComment);
        DumpText(output, "wlc", pl.WholeLineComment);
        DumpText(output, "mlo", pl.MultilineCommentOpen);
        DumpText(output, "mlc", pl.MultilineCommentClose);
        DumpText(output, "sl", pl.StringLiteral);
        DumpText(output, "sle", pl.StringLiteralEscape);
        DumpText(output, "cl", pl.CharacterLiteral);
        DumpText(output, "cle", pl.CharacterLiteralEscape);
        DumpText(output, "bin", pl.BinaryLiteralPrefix);
        DumpText(output, "oct", pl.OctalLiteralPrefix);
        DumpText(output, "hex", pl.HexadecimalLiteralPrefix);
        DumpText(output, "neg", pl.NegativeLiteralPrefix);
        DumpText(output, "dp", pl.DecimalPointInfix);
        DumpText(output, "exp", pl.ExponentInfix);
        DumpText(output, "shebang", pl.Shebang);
        DumpText(output, "marker", pl.LineMarker);
        DumpText(output, "sd", pl.StartDefinition);
        DumpText(output, "pd", pl.ProlongDefinition);
        DumpText(output, "ed", pl.EndDefinition);
        DumpText(output, "si", pl.StartIfdef);
        DumpText(output, "ei", pl.EndIfdef);
        DumpText(output, "sn", pl.StartIfndef);
        DumpText(output, "en", pl.EndIfndef);
        DumpRegexpSet(output, "type", pl.TypeNotation);
        DumpRegexpSet(output, "function", pl.FunctionNotation);
        W(output, "\n");
        var n = 0;
        foreach (var rw in pl.ReservedWords)
        {
            W(output, " %S:%c:%d", rw.Word, rw.Colour, ReservedWords.IsReservedWord(pl.BuiltInKeywords, rw.Word, rw.Colour));
            if (++n % 10 == 0) W(output, "\n");
        }
        W(output, "\n");
        foreach (var cc in pl.CustomColours)
            W(output, " colour <%S> %c like %c\n", cc.Name, cc.Value, cc.LikeThis);
        if (pl.Program is not null) DumpBlock(output, pl.Program, 1);
    }

    private void DumpClassifier(TextStream? output, TextStream label, LsClassifier lc)
    {
        if (lc.Rules.Count == 0) return;
        W(output, " %S\n", label);
        foreach (var r in lc.Rules)
        {
            W(output, "  rule neg=%d ac=%d strip=%d", r.Condition.Negated, r.Condition.AtomicCondition, r.Pattern.StripIndents);
            DumpText(output, "from", r.Pattern.ParsedFrom);
            for (var i = 0; i < r.Pattern.NoTokens; i++)
            {
                var tok = r.Pattern.Tokens[i];
                if (tok.Wildcard >= 0)
                    W(output, " W%d%s%s%s", tok.Wildcard, tok.Whitespace ? "w" : "", tok.Nonwhitespace ? "n" : "",
                        tok.Digital ? "d" : "");
                else W(output, " F<%S>", tok.FixedContent);
            }
            W(output, " => %d opts=%x newpar=%d", r.Outcome.OutcomeId, r.Outcome.OptionsApplied, r.Outcome.NewParagraph);
            DumpText(output, "error", r.Outcome.Error);
            W(output, "\n");
        }
    }

    private void DumpNotation(TextStream? output, LsNotation ntn)
    {
        W(output, "notation <%S> fn=%d trim=%d/%d", ntn.Name, ntn.FootnotesInCommentary,
            ntn.HolonsTrimmedAbove, ntn.HolonsTrimmedBelow);
        foreach (var ext in ntn.RecognisedFilenameExtensions) W(output, " ext<%S>", ext);
        for (var i = 0; i < WebNotation.NoDefinedMarkers; i++)
        {
            DumpText(output, "l", ntn.LeftMarker[i]);
            DumpText(output, "r", ntn.RightMarker[i]);
        }
        W(output, "\n");
        DumpClassifier(output, Tx("main"), ntn.MainClassifier);
        for (var i = 0; i < LineClassifiers.NoDefinedOutcomes; i++)
        {
            var label = Str.New();
            W(label, "residue %d", i);
            DumpClassifier(output, label, ntn.ResidueClassifier[i]);
            Str.Clear(label);
            W(label, "options %d", i);
            DumpClassifier(output, label, ntn.OptionsClassifier[i]);
        }
    }

    private void DumpConventions(TextStream? output, LsConventions conv)
    {
        W(output, "conventions level=%d\n", conv.Level);
        for (var i = 0; i < Conventions.NoDefinedValues; i++)
            if (conv.SettingMade[i])
            {
                W(output, "  %d: %d", i, conv.IntegerValue[i]);
                DumpText(output, "t", conv.TextualValue[i]);
                DumpText(output, "t2", conv.TextualValue2[i]);
                W(output, "\n");
            }
    }

    private void DumpObjects(TextStream? output, WclDeclaration d)
    {
        foreach (var x in d.Declarations)
        {
            if (x.ObjectDeclared is null) { DumpObjects(output, x); continue; }
            switch (x.DeclarationType)
            {
                case Wcl.LanguageType: DumpLanguage(output, (ProgrammingLanguage)x.ObjectDeclared); break;
                case Wcl.NotationType: DumpNotation(output, (LsNotation)x.ObjectDeclared); break;
                case Wcl.ConventionsType: DumpConventions(output, (LsConventions)x.ObjectDeclared); break;
            }
            DumpObjects(output, x);
        }
    }

    // ------------------------------------------------------------------------
    // Scenarios

    private void Rewrites()
    {
        P("== rewrites\n");
        string[] samples = ["plain", "a<b>c", "@<Name@>", "[[x]]", "--- -- -", "\\(x\\)", "''quoted''", "x\ty"];
        var g = lit.Wcl.GlobalResources();
        foreach (var x in g.Declarations)
        {
            if (x.DeclarationType != Wcl.NotationType) continue;
            var ntn = (LsNotation)x.ObjectDeclared!;
            NotationRewritingMachine[] machines = [ntn.Preprocessor, ntn.Postprocessor, ntn.CodePreprocessor,
                ntn.CodePostprocessor, ntn.CommentaryPreprocessor, ntn.CommentaryPostprocessor];
            for (var m = 0; m < 6; m++)
                foreach (var sample in samples)
                {
                    var input = Tx(sample);
                    var output = Str.New();
                    lit.WebNotation.Rewrite(output, input, machines[m]);
                    if (Str.Ne(input, output)) P("%S %d <%S> -> <%S>\n", ntn.Name, m, input, output);
                }
        }
    }

    private void ReadWcl(string path)
    {
        P("== wcl %s\n", path);
        var file = Filenames.FromText(Path_(path));
        var d = lit.Wcl.ReadForTypeOnlyForgivingly(file, Wcl.MiscellanyType);
        DumpDeclaration(o, d, 0);
        if (Wcl.IsCorrect(d))
        {
            lit.Wcl.ParseDeclarations(d);
            P("-- parsed\n");
            DumpDeclaration(o, d, 0);
            DumpObjects(o, d);
        }
        P("-- read\n");
        var d2 = lit.Wcl.ReadAnything(file);
        P("%s\n", d2 is not null ? "(read)" : "(none)");
    }

    private LsWeb? ReadWeb(string path, bool asExtension, bool hashed)
    {
        P("== web %s\n", path);
        var t = Path_(path);
        WclDeclaration? d;
        if (asExtension)
        {
            d = lit.Wcl.ReadWebOrHalt(null, Filenames.FromText(t), null);
        }
        else
        {
            Filename? file = Filenames.FromText(t);
            Pathname? p = null;
            if (TextFiles.Exists(lit.Foundation, file) == false)
            {
                p = Pathnames.FromText(t);
                file = null;
            }
            d = lit.Wcl.ReadWeb(p, file);
        }
        if (d is null)
        {
            P("(unreadable)\n");
            return null;
        }
        var w = WebStructure.FromDeclaration(d)!;
        if (asExtension)
        {
            var pl = lit.Languages.Find(w, Tx("Inform 7"));
            WebStructure.SetLanguage(w, pl!);
        }
        lit.WebStructure.ReadWebSource(w, false, false);
        DumpWeb(o, w, hashed);
        return w;
    }

    private void Fragments()
    {
        P("== fragments\n");
        const string code = "x = 1; ! a comment\n\"a string\" 'c' /* block\ncomment */ y\n\n# hash\nlast";
        foreach (var language in new[] { "Inform 6", "C", "Python", "None" })
        {
            var pl = lit.Languages.Find(null, Tx(language));
            var tfp = TextFiles.Nowhere();
            tfp.LineCount = 10;
            var lsu = lit.LiterateSource.CodeFragmentToUnit(lit.WebNotation.Default(false), pl, Tx(code), tfp);
            P("fragment in %s\n", language);
            DumpUnit(o, lsu);
        }
    }

    private void Bibliographic(LsWeb w)
    {
        P("== bibliographic\n");
        foreach (var k in new[] { "Title", "Capitalized Title", "Capitalised Author", "Purpose", "Licence",
            "License", "Build Number", "Nonexistent", "Version Number", "Semantic Version Number" })
        {
            var key = Tx(k);
            var value = Quiddity.Literate.Bibliographic.GetDatum(w, key);
            P("%s: <%S> exists=%d set=%d\n", k, value, Quiddity.Literate.Bibliographic.DataExists(w, key),
                Quiddity.Literate.Bibliographic.DatumHasBeenSet(w, key));
        }
    }

    private void References(LsColony c, LsWeb? wm, string[] texts)
    {
        P("== references %s\n", wm is not null ? "with web" : "without web");
        var forHtml = Filenames.FromText(Path_("webs/docs/out/page.html"));
        foreach (var t in texts)
        {
            var text = Tx(t);
            var url = Str.New();
            var title = Str.New();
            var r = lit.Colonies.ResolveReferenceInWeave(c, url, title, forHtml, text, wm, null, out var ext);
            P("<%s> r=%d ext=%d url=<%S> title=<%S>\n", t, r, ext, url, title);
        }
    }

    private void Colonies(LsWeb multi)
    {
        P("== colony\n");
        var file = Filenames.FromText(Path_("webs/colony.inweb"));
        var d = lit.Wcl.ReadAnything(file);
        if (d is null)
        {
            P("(none)\n");
            return;
        }
        DumpDeclaration(o, d, 0);
        var c = (LsColony)d.ObjectDeclared!;
        P("colony home=<%S> assets=<%S>\n", c.Home, c.AssetsPath);
        P("colony home path=%p\n", Quiddity.Literate.Colonies.Home(c));
        foreach (var cm in c.Members)
        {
            P("member <%S> path=<%S> weave=<%S> leaf=<%S> pattern=<%S> nav=<%S> crumbs=<%S> ext=%d internal=%d loaded=%d\n",
                cm.Name, cm.Path, cm.WeavePath, cm.HomeLeaf, cm.DefaultPatternName,
                cm.NavigationName, cm.Crumbs, cm.External, cm.InternalDeclaration is not null ? 1 : 0,
                cm.Loaded is not null ? 1 : 0);
            foreach (var br in cm.BreadcrumbTail)
                P("  crumb <%S> <%S>\n", br.BreadcrumbText, br.BreadcrumbLink);
            P("  weave path %p\n", lit.Colonies.WeavePath(cm));
        }
        P("find multi: %d\n", lit.Colonies.FindLsColonyMember(multi) is not null ? 1 : 0);
        References(c, multi, ["https://example.com/x", "a.b", "classic", "multi: First Section",
            "First Section", "Getting Started", "Chapter 1", "Pythonic", "multi", "The notes -> Notes",
            "Introduction", "multi: Extras"]);
        References(c, null, ["no such thing", "classic", "Notes", "x: y"]);
        var link = Str.New();
        lit.Colonies.LinkUrl(link, c, Tx("//classic//"), Filenames.FromText(Path_("webs/docs/index.html")));
        P("link <%S>\n", link);
        var crumbs = Str.New();
        var first = c.Members[0];
        lit.Colonies.DropInitialBreadcrumbs(crumbs, c, Filenames.FromText(Path_("webs/docs/index.html")),
            first.BreadcrumbTail);
        P("crumbs <%S>\n", crumbs);
        P("assets %p\n", lit.Colonies.AssetsPath(c, multi));
    }
}

/// <summary>Locates the repository.</summary>
internal static class GoldenMaster
{
    public static string RepositoryRoot { get; } = FindRepositoryRoot();

    private static string FindRepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "Quiddity.slnx")))
                return dir.FullName;
        throw new DirectoryNotFoundException("could not find the repository root (Quiddity.slnx)");
    }
}
