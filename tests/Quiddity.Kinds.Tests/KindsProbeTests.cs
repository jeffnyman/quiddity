using System.Text;
using Quiddity.Foundation;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Kinds.Tests;

/// <summary>
/// Makes the calls of <c>Data/kinds-probe.c</c>, a probe compiled with the reference build's
/// <c>kinds-test</c>, and compares the output with its transcripts
/// (<c>Data/kinds-oracle-*.txt</c>): every kit's Neptune files and the full state they
/// produce, the parsing and writing of kinds, conformance and compatibility, arithmetic on
/// kinds and unit derivations, scalings, promotion to real arithmetic, kind variables,
/// subkinds, the errors of malformed Neptune files, and the transcription of star templates.
/// </summary>
public sealed class KindsProbeTests
{
    private static readonly string DataDir = Path.Combine(AppContext.BaseDirectory, "Data");
    private static readonly string Root = Path.Combine(GoldenMaster.Root, "kinds-test");
    private static readonly string Extensions = Path.Combine(GoldenMaster.RepositoryRoot, "upstream", "Internal", "Extensions");

    private readonly KindsTestTool tool;
    private readonly FoundationModule f;
    private readonly WordsModule w;
    private readonly KindsModule m;
    private readonly TextStream output;

    public KindsProbeTests()
    {
        // The probe's standard output is unbuffered, so its output and errors interleave.
        output = Streams.NewInMemory();
        tool = KindsTestTool.Start(output, output);
        f = tool.F;
        w = tool.W;
        m = tool.K;
    }

    [Theory]
    [InlineData("kits")]
    [InlineData("kits16")]
    [InlineData("errors")]
    public void MatchesOracleTranscript(string mode)
    {
        tool.Load(KindsTestCases.Slashed(Path.Combine(Root, "Syntax.preform")));
        f.DebugLog = f.StdOut;
        Streams.EnableDebugging(f.DebugLog);
        var bad = KindsTestCases.Slashed(Path.Combine(DataDir, "bad.neptune"));
        if (mode == "errors")
        {
            try
            {
                Errors(bad);
            }
            catch (FatalErrorException)
            {
            }
        }
        else
        {
            f.DebuggingLog.SetAspect(m.KindCreationsDA, true);
            LoadKit("Basic Inform.i7xd", "BasicInformKit", "Macros.neptune");
            LoadKit("Basic Inform.i7xd", "BasicInformKit", "Protocols.neptune");
            LoadKit("Basic Inform.i7xd", "BasicInformKit", "Core.neptune");
            LoadKit("Basic Inform.i7xd", "BasicInformKit", "Punctuation.neptune");
            LoadKit("Basic Inform.i7xd", "BasicInformKit", "Files.neptune");
            if (mode == "kits16")
            {
                LoadKit("Basic Inform.i7xd", "Architecture16Kit", "BasicIO.neptune");
            }
            else
            {
                LoadKit("Basic Inform.i7xd", "Architecture32Kit", "BasicIO.neptune");
                LoadKit("Basic Inform.i7xd", "Architecture32Kit", "Glk.neptune");
                LoadKit("Basic Inform.i7xd", "Architecture32Kit", "VersionNumbers.neptune");
            }
            LoadKit("Standard Rules.i7xd", "WorldModelKit", "Actions.neptune");
            LoadKit("Standard Rules.i7xd", "WorldModelKit", "Figures.neptune");
            LoadKit("Standard Rules.i7xd", "WorldModelKit", "Scenes.neptune");
            LoadKit("Standard Rules.i7xd", "WorldModelKit", "Sounds.neptune");
            LoadKit("Standard Rules.i7xd", "WorldModelKit", "Times.neptune");
            LoadKit("Standard Rules.i7xd", "CommandParserKit", "Parsing.neptune");
            LoadKit("Standard Rules.i7xd", "DialogueKit", "Dialogue.neptune");
            f.DebuggingLog.SetAspect(m.KindCreationsDA, false);
            DumpAll();
            if (mode == "kits16")
            {
                Templates();
            }
            else
            {
                KindsList();
                Matrix();
                Units();
                Scalings();
                Generalised();
                Variables();
                Subkinds();
                Templates();
                Literals();
                ParseVariableNames();
                P("\nstatistics: %d %d %d\n", m.NoBaseKindsCreated, m.NoIntermediateKindsCreated,
                    m.NoConstructedKindsCreated);
            }
        }

        var expected = File.ReadAllText(Path.Combine(DataDir, "kinds-oracle-" + mode + ".txt"), Encoding.UTF8);
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(output)).Replace(bad, "bad.neptune", StringComparison.Ordinal);
        var expectedLines = expected.Split('\n');
        var actualLines = actual.Split('\n');
        for (var i = 0; i < Math.Min(expectedLines.Length, actualLines.Length); i++)
            Assert.True(expectedLines[i] == actualLines[i],
                $"line {i + 1}:\nexpected: {expectedLines[i]}\nactual:   {actualLines[i]}");
        Assert.Equal(expected, actual);
    }

    // ------------------------------------------------------------------------
    // Helpers, as in the probe

    private void P(string format, params object?[] args) => f.Print(format, args);

    private static TextStream T(string s) => Str.Literal(s);

    private void Heading(string s) => P("\n== %s\n", s);

    private static TextStream Name(TextStream? s) => s ?? T("-");

    private void LoadKit(string ext, string kit, string file)
    {
        var path = KindsTestCases.Slashed(Path.Combine(Extensions, "Graham Nelson", ext, "Materials", "Inter", kit, "kinds", file));
        P("-- load %s/%s\n", kit, file);
        NeptuneFiles.Load(m, Filenames.FromText(Str.Literal(path)));
    }

    private Kind? K(string s)
    {
        var wd = w.Feeds.FeedText(T(s));
        if (w.Preform.ParseNtAgainstWordRange(m.Nonterminals.KKind, wd) != 0)
            return (Kind?)w.Nonterminals.MostRecentResultP;
        return null;
    }

    private Wording Fed(string s) => w.Feeds.FeedText(T(s));

    private void DumpConstructor(KindConstructor con)
    {
        P("con %d %S: group %d arity %d variance %d/%d tupling %d/%d\n",
            con.AllocationId, con.ExplicitIdentifier, con.Group, con.ConstructorArity,
            con.Variance[0], con.Variance[1], con.Tupling[0], con.Tupling[1]);
        var s = KindConstructors.GetName(m, con, false);
        var p = KindConstructors.GetName(m, con, true);
        P("  names <%W> <%W> noun %d cached %d defined %d superkind-set %d\n", s, p,
            con.DtTag is not null, con.CachedKind is not null,
            con.WhereDefinedInSourceText is not null, con.SuperkindSetAt is not null);
        P("  incompletely %d next-free %d ccm %d forbid %d default '%S' coincide %d\n",
            con.IsIncompletelyDefined, con.NextFreeValue, con.ConstantCompilationMethod,
            con.ForbidAssertionCreation, Name(con.DefaultValue), con.CanCoincideWithProperty);
        P("  compare '%S' dimensionless %d form ", Name(con.ComparisonRoutine), con.Dimensionless);
        KindsDimensions.Logger(m, f.StdOut, con.DimensionalForm);
        P(" fixed %d relative %S class %d\n", con.DimensionalFormFixed,
            con.RelativeKind is not null ? con.RelativeKind.ExplicitIdentifier : T("-"), con.ClassNumber);
        for (var dimr = con.DimRules.Multiplications; dimr is not null; dimr = dimr.Next)
            P("  times %u = %u\n", dimr.Right, dimr.Outcome);
        P("  blocks %d/%d/%d exchange %d distinguish '%S' loop '%S'\n",
            con.ShortBlockSize, con.LongBlockSize, con.FlexibleLongBlockSize,
            con.CanExchange, Name(con.DistinguishFunction), Name(con.LoopDomainSchema));
        foreach (var kci in con.Instances)
            P("  instance '%S' = '%S' = %d (%d)\n", kci.NaturalLanguageName, kci.Identifier,
                kci.Value, kci.ValueSpecified);
        P("  say '%S' actions '%S' understand '%S' recognise '%S'\n", Name(con.PrintIdentifier),
            Name(con.ACTIONSIdentifier), Name(con.UnderstandFunction), Name(con.RecogniseFunction));
        P("  functions '%S' '%S' '%S' '%S' '%S' '%S' '%S' '%S' '%S' '%S' '%S'\n",
            Name(con.CreateFunction), Name(con.CastFunction), Name(con.CopyFunction),
            Name(con.CopyShortBlockFunction), Name(con.QuickCopyFunction),
            Name(con.DestroyFunction), Name(con.MakeMutableFunction), Name(con.HashFunction),
            Name(con.LongBlockSizeFunction), Name(con.SerialiseFunction),
            Name(con.UnserialiseFunction));
        for (var op = 0; op < KindsDimensions.NoDefinedOperationValues; op++)
            foreach (var ars in con.ArithmeticSchemas[op])
                P("  schema %d: '%S' '%S' '%S'\n", op, Name(ars.OperandsUnparsed[0]),
                    Name(ars.OperandsUnparsed[1]), Name(ars.Schema));
        P("  modulus %d spec '%S' index '%S' '%S' '%S' priority %d linguistic %d grey %d doc '%S'\n",
            con.ArithmeticModulus, Name(con.SpecificationText), Name(con.IndexDefaultValue),
            Name(con.IndexMinimumValue), Name(con.IndexMaximumValue), con.IndexPriority,
            con.Linguistic, con.IndexedGreyIfEmpty, Name(con.DocumentationReference));
        for (var dtcr = con.FirstCastingRule; dtcr is not null; dtcr = dtcr.NextCastingRule)
            P("  cast from '%S' %S\n", Name(dtcr.CastFromKindUnparsed),
                dtcr.CastFromKind is not null ? dtcr.CastFromKind.ExplicitIdentifier : T("-"));
        for (var dti = con.FirstInstanceRule; dti is not null; dti = dti.NextInstanceRule)
            P("  instance of '%S' %S\n", Name(dti.InstanceOfThisUnparsed),
                dti.InstanceOfThis is not null ? dti.InstanceOfThis.ExplicitIdentifier : T("-"));
        for (var dtcs = con.FirstComparisonSchema; dtcs is not null; dtcs = dtcs.NextComparisonSchema)
            P("  comparison '%S' '%S'\n", Name(dtcs.ComparatorUnparsed), Name(dtcs.ComparisonSchema));
    }

    private void DumpAll()
    {
        Heading("constructors");
        foreach (var con in f.Memory.LoopOver<KindConstructor>()) DumpConstructor(con);
        Heading("macros");
        foreach (var tmd in f.Memory.LoopOver<KindMacroDefinition>())
        {
            P("macro %S: %d lines\n", tmd.KindMacroName, tmd.KindMacroLineCount);
            for (var i = 0; i < tmd.KindMacroLineCount; i++)
            {
                var stc = tmd.KindMacroLine[i];
                P("  %s %d %d '%S' '%S' %d\n", stc.WhichKindCommand!.TextOfCommand,
                    stc.BooleanArgument, stc.NumericArgument, stc.TextualArgument,
                    stc.ConstructorArgument, stc.CcmArgument);
            }
        }
        Heading("templates");
        foreach (var ttd in f.Memory.LoopOver<KindTemplateDefinition>())
            P("template %S:\n%S", ttd.TemplateName, ttd.TemplateText);
        foreach (var i in f.Memory.LoopOver<StarInvention>())
            P("invention %S for %S\n", i.Template!.TemplateName, i.Apropos!.ExplicitIdentifier);
        foreach (var set in f.Memory.LoopOver<AdditionalPropertySet>())
        {
            P("properties of %S\n", set.OwnerName);
            foreach (var ap in set.Properties)
                P("  %d %S = %S\n", ap.Attr, ap.PropertyName, ap.ValueText);
        }
        Heading("familiar");
        Kind?[] familiar = [m.KValue, m.KStoredValue, m.KPointerValue, m.KSayableValue,
            m.KUnderstandableValue, m.KArithmeticValue, m.KRealArithmeticValue, m.KEnumeratedValue,
            m.KVoid, m.KNil, m.KUnknown, m.KEquation, m.KGrammaticalGender, m.KNaturalLanguage,
            m.KNumber, m.KObject, m.KAbstractObject, m.KRealNumber, m.KResponse, m.KSnippet, m.KTable,
            m.KText, m.KTruthState, m.KUnicodeCharacter, m.KUseOption, m.KVerb, m.KVersionNumber,
            m.KRulebookOutcome, m.KUnderstanding];
        for (var i = 0; i < familiar.Length; i++)
            P("%d: %u\n", i, familiar[i]);
        KindConstructor?[] cons = [m.ConTupleEntry, m.ConVoid, m.ConNil, m.ConUnknown,
            m.ConIntermediate, m.ConKindVariable, m.ConListOf, m.ConDescription, m.ConRelation,
            m.ConRule, m.ConRulebook, m.ConActivity, m.ConPhrase, m.ConProperty, m.ConTableColumn,
            m.ConCombination, m.ConVariable];
        for (var i = 0; i < cons.Length; i++)
            P("%d: %S\n", i, cons[i] is not null ? cons[i]!.ExplicitIdentifier : T("-"));
        P("base kinds:");
        foreach (var b in Kinds.LoopOverBaseKinds(m)) P(" %u", b);
        P("\n");
    }

    private static readonly string[] KindTexts =
    [
        "number", "real number", "text", "truth state", "object", "value", "arithmetic value",
        "real arithmetic value", "enumerated value", "sayable value", "understandable value",
        "pointer value", "stored value", "list of numbers", "list of texts", "lists of numbers",
        "list of lists of numbers", "list of values", "list", "relation of numbers",
        "relation of numbers to texts", "relation", "relation of objects to objects",
        "phrase number -> text", "phrase (number, text) -> nothing", "phrase nothing -> number",
        "phrase (number, number, number) -> list of numbers", "phrase number -> (phrase number -> number)",
        "phrase (phrase number -> number) -> number", "phrase value -> value",
        "rule", "rulebook", "number based rule", "text based rulebook producing a number",
        "object-based rulebook", "object based rulebook producing a number",
        "object-based rule producing text", "object-based rule producing a text",
        "object-based rule", "action-based rule", "action-based rulebook", "indexed text",
        "indexed texts", "stored action", "either-or property", "number valued property",
        "property", "truth state valued property", "texts valued table column",
        "table column", "activity on numbers", "activity", "activity on nothing",
        "description of numbers", "description", "combination (number, text)", "number variable",
        "time", "scene", "figure name", "sound name", "external file", "internal file",
        "version number", "unicode character", "use option", "verb", "response", "snippet",
        "action name", "glk window type", "dialogue beat", "the number", "a number",
        "(number)", "((list of (numbers)))", "list of (texts)", "frog", "list of frogs",
        "relation of numbers to", "phrase -> number", "K", "list of K", "value of kind K",
        "objects", "texts", "real numbers", "times", "number based rulebook producing nothing",
    ];

    private void KindsList()
    {
        var o = f.StdOut;
        Heading("kinds");
        foreach (var text in KindTexts)
        {
            var x = K(text);
            P("'%s': ", text);
            if (x is null)
            {
                P("no\n");
                continue;
            }
            P("%u / ", x);
            KindsTextual.WritePlural(m, o, x);
            P(" / ");
            KindsTextual.WriteArticled(m, o, x);
            P(" / ");
            KindsTextual.WriteAsHtml(m, o, x);
            P("\n  def %d semi %d kok %d qn %d enum %d und %d block %d obj %d sub %d builtin %d neptune %d",
                KindsBehaviour.Definite(m, x), KindsBehaviour.Semidefinite(m, x),
                KindsBehaviour.IsKindOfKind(x), KindsBehaviour.IsQuasinumerical(m, x),
                KindsBehaviour.IsAnEnumeration(m, x), KindsBehaviour.IsUnderstandable(m, x),
                KindsBehaviour.UsesBlockValues(m, x), KindsBehaviour.IsObject(m, x),
                KindsBehaviour.IsSubkindOfObject(m, x), KindsBehaviour.IsBuiltIn(x),
                KindsBehaviour.ComesFromNeptune(x));
            P(" id %S cmp %S sb %d lb %d flb %d named %d signed %d fp %d dimless %d derived %d sf %d",
                Name(KindsBehaviour.GetIdentifier(x)), Name(KindsBehaviour.GetComparisonRoutine(m, x)),
                KindsBehaviour.GetShortBlockSize(x), KindsBehaviour.GetLongBlockSize(x),
                KindsBehaviour.GetFlexibleLongBlockSize(x),
                KindsBehaviour.HasNamedConstantValues(m, x), KindsBehaviour.UsesSignedComparisons(x),
                KindsFloatingPoint.UsesFloatingPoint(m, x), KindsDimensions.Dimensionless(m, x),
                KindsDimensions.KindIsDerived(m, x), KindsBehaviour.ScaleFactor(m, x));
            P(" arity %d super %u weak %u deref %u\n", Kinds.ArityOfConstructor(x),
                Latticework.Super(m, x), Kinds.Weaken(m, x, m.KObject), Kinds.DereferenceProperties(m, x));
            for (var op = 0; op < KindsDimensions.NoDefinedOperationValues; op++)
            {
                var s = KindsBehaviour.GetArithmeticSchema(m, op, x, x);
                if (s is not null) P("  schema %d: %S\n", op, s);
            }
        }
        Heading("prototypes");
        string[] protos = ["K", "list of K", "arithmetic value of kind K",
            "list of arithmetic values of kind K", "phrase K -> L", "value of kind K"];
        foreach (var proto in protos)
        {
            var wd = Fed(proto);
            var r = w.Preform.ParseNtAgainstWordRange(m.Nonterminals.KKindPrototype, wd);
            P("'%s': %d", proto, r);
            if (r != 0) P(" %u", w.Nonterminals.MostRecentResultP);
            P("\n");
            r = w.Preform.ParseNtAgainstWordRange(m.Nonterminals.KKindAsNameToken, wd);
            P("  as name token: %d\n", r);
        }
        string[] names = ["name of kind of arithmetic value", "name of kind K",
            "name of kind of value K", "(name of kind number)", "name of kind of frog"];
        foreach (var name in names)
        {
            var wd = Fed(name);
            var r = w.Preform.ParseNtAgainstWordRange(m.Nonterminals.KKindAsNameToken, wd);
            P("'%s': %d", name, r);
            if (r != 0 && w.Nonterminals.MostRecentResultP is not null) P(" %u", w.Nonterminals.MostRecentResultP);
            P("\n");
        }
    }

    private static readonly string[] MatrixTexts =
    [
        "number", "real number", "text", "object", "value",
        "arithmetic value", "sayable value", "list of numbers", "list of values",
        "list of real numbers", "phrase number -> text", "phrase value -> text",
        "relation of numbers to texts", "time", "nothing", "scene", "number based rule",
    ];

    private void Matrix()
    {
        Heading("matrix");
        var ks = new List<Kind?>();
        foreach (var text in MatrixTexts)
            ks.Add(text == "nothing" ? m.KNil : K(text));
        foreach (var a in ks)
            foreach (var b in ks)
                P("%u | %u: conf %d compat %d join %u meet %u\n", a, b,
                    Kinds.ConformsTo(m, a, b), Kinds.Compatible(m, a, b),
                    Latticework.Join(m, a, b), Latticework.Meet(m, a, b));
    }

    private void Units()
    {
        Heading("units");
        var log = f.DebuggingLog;
        log.SetAspect(m.KindCreationsDA, true);
        string[] units = ["length", "mass", "duration", "area", "velocity", "force",
            "energy", "angle", "frequency", "temperature"];
        var us = new List<Kind>();
        foreach (var u in units)
        {
            var k = Kinds.NewBase(m, Fed(u), m.KValue);
            us.Add(k);
            P("%s: %d\n", u, KindsBehaviour.ConvertToUnit(m, k));
        }
        Kind l = us[0], mass = us[1], d = us[2], a = us[3], v = us[4], force = us[5],
            e = us[6], ang = us[7], fr = us[8], temp = us[9];
        KindsDimensions.DimSetMultiplication(m, l, l, a);
        KindsDimensions.DimSetMultiplication(m, v, d, l);
        KindsDimensions.DimSetMultiplication(m, mass, v, force);
        KindsDimensions.DimSetMultiplication(m, force, l, e);
        KindsDimensions.DimSetMultiplication(m, l, ang, l);
        KindsDimensions.DimSetMultiplication(m, fr, d, m.KNumber);
        KindsDimensions.DimSetMultiplication(m, l, l, a);
        KindsDimensions.DimSetMultiplication(m, a, l, e);
        KindsDimensions.DimSetMultiplication(m, m.KText, l, a);
        KindsDimensions.DimSetMultiplication(m, Kinds.UnaryCon(m, m.ConListOf!, l), l, a);
        KindsDimensions.DimSetSubtraction(m, temp, temp, ang);
        KindsDimensions.DimSetSubtraction(m, temp, l, ang);
        log.SetAspect(m.KindCreationsDA, false);
        KindsDimensions.LogUnitAnalysis(m);
        Kind?[] ak = [m.KNumber, m.KRealNumber, l, mass, d, a, v, force, e, ang, fr, temp, m.KText];
        foreach (var x in ak)
        {
            foreach (var y in ak)
            {
                P("%u, %u:", x, y);
                for (var op = 0; op <= KindsDimensions.TotalOperation; op++)
                    P(" %u", KindsDimensions.ArithmeticOnKinds(m, x, y, op));
                P("\n");
            }
            P("%u unary:", x);
            for (var op = 0; op <= KindsDimensions.TotalOperation; op++)
                P(" %u", KindsDimensions.ArithmeticOnKinds(m, x, null, op));
            P("\n");
            for (var nn = 1; nn <= 3; nn++)
                for (var mm = 1; mm <= 3; mm++)
                    P("  ^%d/%d %u\n", nn, mm, KindsDimensions.ToRationalPower(m, x, nn, mm));
        }
        var ix = KindsDimensions.ArithmeticOnKinds(m, v, v, KindsDimensions.TimesOperation);
        var iy = KindsDimensions.ArithmeticOnKinds(m, ix, mass, KindsDimensions.TimesOperation);
        var iz = KindsDimensions.ArithmeticOnKinds(m, l, fr, KindsDimensions.DivideOperation);
        Kind?[] inter = [ix, iy, iz, KindsDimensions.ArithmeticOnKinds(m, ix, ix, KindsDimensions.TimesOperation)];
        foreach (var x in inter)
        {
            P("intermediate %u: ", x);
            var scratch = Str.New();
            f.WriteTo(scratch, "x");
            KindsTextual.Write(m, scratch, x);
            var s = Str.New();
            KindsTextual.Write(m, s, x);
            P("%S / ", s);
            KindsDimensions.IndexUnitSequence(m, f.StdOut, KindsBehaviour.GetDimensionalForm(m, x), true);
            P(" / sf %d eq-self %d eq-%u %d derived %d\n", KindsBehaviour.ScaleFactor(m, x),
                Kinds.Eq(x, x), iy, Kinds.Eq(x, iy), KindsDimensions.KindIsDerived(m, x));
        }
        foreach (var x in ak)
        {
            P("%u: ", x);
            KindsDimensions.IndexUnitSequence(m, f.StdOut, KindsBehaviour.GetDimensionalForm(m, x), false);
            P(" / ");
            KindsDimensions.IndexUnitSequence(m, f.StdOut, KindsBehaviour.GetDimensionalForm(m, x), true);
            P(" / relative %u\n", KindsDimensions.RelativeKind(m, x!));
        }
        int[][] pairs = [[12, 18], [7, 5], [1000, 60], [1, 1], [360, 1000]];
        foreach (var pr in pairs)
            P("gcd/lcm %d %d: %d %d\n", pr[0], pr[1],
                KindsDimensions.Gcd(pr[0], pr[1]), KindsDimensions.Lcm(pr[0], pr[1]));
        P("multiplications:");
        foreach (var (left, right, outcome, wn) in KindsDimensions.LoopOverMultiplications(m))
            P(" %u*%u=%u(%d)", left, right, outcome, wn);
        P("\n");
    }

    private void Scalings()
    {
        var o = f.StdOut;
        Heading("scalings");
        int[] modes = [KindsScalings.LpScaledUp, KindsScalings.LpScaledDown, KindsScalings.LpScaledAt, 0];
        int[] ints = [1, 10, 1000, 7, 60];
        double[] reals = [1.0, 0.1, 1000.0, 2.5, 1e-7, 123456789.0, 3.0];
        var bench = KindsScalings.New(true, KindsScalings.LpScaledAt, 1000, 1.0, 0, 0.0);
        KindsScalings.DetermineM(m, ref bench, null, true, false, false);
        KindsScalings.Describe(f, o, bench);
        P("\n");
        var rbench = KindsScalings.New(false, KindsScalings.LpScaledAt, 1, 1.0, 0, 0.0);
        KindsScalings.DetermineM(m, ref rbench, null, true, false, false);
        KindsScalings.Describe(f, o, rbench);
        P("\n");
        for (var mi = 0; mi < 4; mi++)
            for (var ii = 0; ii < 5; ii++)
            {
                for (var eq = 0; eq < 2; eq++)
                {
                    var sc = KindsScalings.New(true, modes[mi], ints[ii], 1.0, ii, 0.0);
                    var r = KindsScalings.DetermineM(m, ref sc, bench, false, eq != 0, ii == 2);
                    KindsScalings.Describe(f, o, sc);
                    KindsScalings.ValueToQuanta(2643, sc, out var q, out var rem);
                    var c = KindsScalings.Contract(sc, 3, out var lose);
                    P(" -> %d; quantum %d q %d r %d enlarge %d contract %d %d cmp %d change %d m %d\n", r,
                        KindsScalings.Quantum(sc), q, rem,
                        KindsScalings.GetIntegerMultiplier(KindsScalings.Enlarge(sc, 4)),
                        c.IntM, lose, KindsScalings.Compare(sc, bench),
                        KindsScalings.InvolvesScaleChange(sc), KindsScalings.GetIntegerMultiplier(sc));
                    KindsScalings.ConvertToReal(ref sc);
                    KindsScalings.Describe(f, o, sc);
                    P("\n");
                }
            }
        for (var mi = 0; mi < 4; mi++)
            for (var ri = 0; ri < 7; ri++)
            {
                var sc = KindsScalings.New(false, modes[mi], 1, reals[ri], 0, reals[(ri + 1) % 7]);
                var r = KindsScalings.DetermineM(m, ref sc, rbench, false, ri % 2 != 0, false);
                KindsScalings.Describe(f, o, sc);
                var c = KindsScalings.Contract(sc, 3, out var lose);
                P(" -> %d; rq %g v2q %g enlarge %g contract %g %d cmp %d change %d\n", r,
                    KindsScalings.RealQuantum(sc), KindsScalings.RealValueToQuanta(12.5, sc),
                    KindsScalings.Enlarge(sc, 4).RealM, c.RealM, lose,
                    KindsScalings.Compare(sc, rbench), KindsScalings.InvolvesScaleChange(sc));
            }
        var first = KindsScalings.New(true, KindsScalings.LpScaledUp, 10, 1.0, 0, 0.0);
        KindsScalings.DetermineM(m, ref first, null, true, false, false);
        KindsScalings.Describe(f, o, first);
        P("\n");
        var rfirst = KindsScalings.New(false, KindsScalings.LpScaledAt, 1, 2.0, 0, 0.0);
        KindsScalings.DetermineM(m, ref rfirst, null, true, false, false);
        KindsScalings.Describe(f, o, rfirst);
        P("\n");
        var twice = KindsScalings.New(true, KindsScalings.LpScaledAt, 10, 1.0, 0, 0.0);
        KindsScalings.DetermineM(m, ref twice, bench, false, false, true);
        KindsScalings.Describe(f, o, twice);
        P("\n");
    }

    private void Generalised()
    {
        Heading("generalised kinds");
        Kind?[] ks = [m.KNumber, m.KRealNumber, m.KText, K("time")];
        foreach (var k in ks)
        {
            var gK = KindsFloatingPoint.NewGk(k);
            KindsFloatingPoint.LogGk(m, gK);
            P(" real %d -> ", KindsFloatingPoint.IsReal(m, gK));
            var r = KindsFloatingPoint.ToReal(m, gK);
            KindsFloatingPoint.LogGk(m, r);
            P(" -> ");
            var i = KindsFloatingPoint.ToInteger(m, r);
            KindsFloatingPoint.LogGk(m, i);
            P(" -> ");
            KindsFloatingPoint.LogGk(m, KindsFloatingPoint.ToReal(m, i));
            P(" underlying %u int %u real %u\n", KindsFloatingPoint.Underlying(i),
                KindsFloatingPoint.IntegerEquivalent(m, k), KindsFloatingPoint.RealEquivalent(m, k));
        }
    }

    private void Variables()
    {
        var o = f.StdOut;
        var log = f.DebuggingLog;
        Heading("variables");
        var a = Kinds.VarConstruction(m, 1, null);
        var kv = Kinds.VarConstruction(m, 11, m.KArithmeticValue);
        var l = Kinds.VarConstruction(m, 12, null);
        var lk = Kinds.UnaryCon(m, m.ConListOf!, kv);
        var ll = Kinds.UnaryCon(m, m.ConListOf!, l);
        var ph = Kinds.BinaryCon(m, m.ConPhrase!, Kinds.BinaryCon(m, m.ConTupleEntry!, l, m.KVoid), lk);
        Kind[] things = [a, kv, l, lk, ll, ph];
        foreach (var t in things)
        {
            P("%u / ", t);
            KindsTextual.WritePlural(m, o, t);
            P(" def %d semi %d inv-K %d inv-L %d var %d stip %u\n",
                KindsBehaviour.Definite(m, t), KindsBehaviour.Semidefinite(m, t),
                KindsBehaviour.InvolvesVar(m, t, 11), KindsBehaviour.InvolvesVar(m, t, 12),
                Kinds.GetVariableNumber(m, t), Kinds.GetVariableStipulation(m, t));
        }
        Kind?[] tests = [m.KNumber, m.KText, m.KRealNumber, Kinds.UnaryCon(m, m.ConListOf!, m.KNumber),
            Kinds.UnaryCon(m, m.ConListOf!, m.KText)];
        int[] modes = [Latticework.MatchKindVariablesAsSymbols, Latticework.MatchKindVariablesInferringValues,
            Latticework.MatchKindVariablesAsValues, Latticework.MatchKindVariablesAsUniversal];
        log.SetAspect(m.KindCheckingDA, true);
        foreach (var mode in modes)
        {
            m.KindCheckerMode = mode;
            foreach (var t in things)
                foreach (var test in tests)
                {
                    var c1 = Kinds.Compatible(m, test, t);
                    var c2 = Kinds.ConformsTo(m, test, t);
                    var c3 = Kinds.Compatible(m, t, test);
                    P("mode %d: %u vs %u: %d %d %d\n", mode, test, t, c1, c2, c3);
                }
            Latticework.ShowVariables(m);
        }
        log.SetAspect(m.KindCheckingDA, false);
        m.KindCheckerMode = Latticework.MatchKindVariablesAsSymbols;
        var slate = new Kind?[27];
        slate[11] = m.KNumber;
        slate[12] = m.KValue;
        foreach (var t in things)
        {
            var changed = false;
            var s = Kinds.Substitute(m, t, slate, ref changed, false);
            var changed2 = false;
            var s2 = Kinds.Substitute(m, t, slate, ref changed2, true);
            var changed3 = false;
            var s3 = Kinds.Substitute(m, t, null, ref changed3, false);
            P("subst %u: %u %d / %u %d / %u %d\n", t, s, changed, s2, changed2, s3, changed3);
        }
        var kvd = new KindVariableDeclaration { KvNumber = 3, KvValue = m.KText, Next = null };
        var vals = new Kind?[27];
        Latticework.UnpackKvd(vals, kvd);
        P("unpacked: %u %u\n", vals[3], vals[4]);
        Kind?[] args = [m.KNumber, m.KText, lk];
        P("function: %u / %u / %u\n", Kinds.FunctionKind(m, 3, args, m.KNumber),
            Kinds.FunctionKind(m, 0, args, null), Kinds.FunctionKind(m, 1, args, null));
        P("pair: %u\n", Kinds.PairKind(m, m.KNumber, m.KText));
        P("contains: %d %d\n", Kinds.Contains(ph, m.ConListOf), Kinds.Contains(ph, m.ConRelation));
        Latticework.ShowFrameVariables(m);
    }

    private void Subkinds()
    {
        var log = f.DebuggingLog;
        Heading("subkinds");
        log.SetAspect(m.KindChangesDA, true);
        log.SetAspect(m.KindCreationsDA, true);
        var animal = Kinds.NewBase(m, Fed("animal"), m.KObject);
        var kr = f.Memory.Create<KindRelationship>();
        kr.Sub = animal;
        kr.Super = m.KObject;
        var dog = Kinds.NewBase(m, Fed("dog"), animal);
        kr = f.Memory.Create<KindRelationship>();
        kr.Sub = dog;
        kr.Super = animal;
        var colour = Kinds.NewBase(m, Fed("colour"), m.KValue);
        KindsBehaviour.ConvertToEnumeration(m, colour);
        var nl = Kinds.NewBase(m, Fed("natural language"), m.KValue);
        var gg = Kinds.NewBase(m, Fed("grammatical gender"), m.KValue);
        KindsBehaviour.ConvertToEnumeration(m, gg);
        var ao = Kinds.NewBase(m, Fed("abstract object"), m.KObject);
        P("natural %u gender %u abstract %u latest %u\n", m.KNaturalLanguage,
            m.KGrammaticalGender, m.KAbstractObject, m.LatestBaseKindOfValue);
        Kind[] ks = [animal, dog, colour, nl, gg, ao];
        foreach (var k in ks)
        {
            P("%u: super %u obj %d sub %d of-animal %d enum %d named %d next %d next %d uncertain %d\n",
                k, Latticework.Super(m, k), KindsBehaviour.IsObject(m, k),
                KindsBehaviour.IsSubkindOfObject(m, k),
                KindsBehaviour.IsObjectOfKind(m, k, animal),
                KindsBehaviour.IsAnEnumeration(m, k),
                KindsBehaviour.HasNamedConstantValues(m, k),
                KindsBehaviour.NewEnumeratedValue(m, k),
                KindsBehaviour.NewEnumeratedValue(m, k),
                KindsBehaviour.IsUncertainlyDefined(k));
            DumpConstructor(k.Construct);
        }
        Kinds.MakeSubkind(m, dog, animal);
        Kinds.MakeSubkind(m, animal, dog);
        Kinds.MakeSubkind(m, dog, dog);
        Kinds.MakeSubkind(m, colour, m.KNumber);
        Kinds.MakeSubkind(m, colour, m.KValue);
        Kinds.MakeSubkindInner(m, animal, dog);
        Kinds.MakeSubkindInner(m, dog, dog);
        P("animal is understood: %d; dog conforms: %d %d\n",
            KindsBehaviour.IsUnderstandable(m, animal), Kinds.ConformsTo(m, dog, animal),
            Kinds.Compatible(m, animal, dog));
        P("join %u meet %u join %u meet %u\n", Latticework.Join(m, dog, animal),
            Latticework.Meet(m, dog, animal), Latticework.Join(m, dog, colour), Latticework.Meet(m, dog, colour));
        log.SetAspect(m.KindChangesDA, false);
        log.SetAspect(m.KindCreationsDA, false);
        KindsBehaviour.SetDocumentationReference(dog, T("DOGS"));
        KindsBehaviour.SetSpecificationText(dog, T("A dog."));
        KindsBehaviour.SetRangeNumber(dog, 7);
        P("dog: %S %S %d\n", KindsBehaviour.GetDocumentationReference(dog),
            KindsBehaviour.GetSpecificationText(dog), KindsBehaviour.GetRangeNumber(dog));
        KindsBehaviour.ConvertToReal(m, K("length"));
        P("length: fp %d\n", KindsFloatingPoint.UsesFloatingPoint(m, K("length")));
    }

    private void Templates()
    {
        Heading("templates");
        var t1 = Syntax.SyntaxTree.New(tool.S);
        Sentences.Break(t1, Fed("The cat is here. Section 1 - Cats"));
        StarTemplates.TranscribeAll(m, t1);
        Node.LogTree(tool.S, f.StdOut, t1.RootNode);
    }

    private void Literals()
    {
        Heading("literals");
        string[] lits = ["0", "12", "-12", "$FF", "$$1011", "(7)", " 9 ", "1a", "$G",
            "999999999999", "-$10", "( 42 )", "Z", "", "$", "12345678901234567890123456789012345678"];
        foreach (var lit in lits)
        {
            var v = KindCommands.ParseLiteralNumber(T(lit), out var bad);
            P("'%s': %d %d\n", lit, v, bad);
        }
    }

    private void ParseVariableNames()
    {
        Heading("variable names");
        string[] names = ["A", "K", "Z", "a", "k", "Ks", "ks", "AB", "s", "S", "Ss", ""];
        foreach (var name in names)
        {
            var wd = Fed(name);
            var ve = Wordings.Nonempty(wd) ? w.Lexer.Word(Wordings.FirstWn(wd)) : null;
            P("'%s': %d %d %d %d flag %d\n", name, KindsTextual.ParseVariable(ve),
                ve is not null ? KindsTextual.ParseKindVariableName(Vocabulary.GetExemplar(ve, true), false) : -1,
                ve is not null ? KindsTextual.ParseKindVariableNameSingular(Vocabulary.GetExemplar(ve, true)) : -1,
                ve is not null ? (w.Preform.ParseNtAgainstWordRange(m.Nonterminals.KFormalVariable, wd) != 0 ? w.Nonterminals.MostRecentResult : 0) : -1,
                ve is not null ? ((ve.Flags & KindsModule.KindFastMC) != 0 ? 1 : 0) : -1);
        }
    }

    private void Errors(string bad)
    {
        var log = f.DebuggingLog;
        log.SetAspect(m.KindCreationsDA, true);
        LoadKit("Basic Inform.i7xd", "BasicInformKit", "Macros.neptune");
        LoadKit("Basic Inform.i7xd", "BasicInformKit", "Protocols.neptune");
        LoadKit("Basic Inform.i7xd", "BasicInformKit", "Core.neptune");
        LoadKit("Basic Inform.i7xd", "BasicInformKit", "Punctuation.neptune");
        P("-- load bad.neptune\n");
        NeptuneFiles.Load(m, Filenames.FromText(Str.Literal(bad)));
        log.SetAspect(m.KindCreationsDA, false);
        var cmd = Str.New();
        string[] commands = ["  new base WIDGET_TY {", "singular: widget", "nonsense: widget", "}",
            "conforms-to: VALUE_TY", "invention *BAD {", "The <kind> has <nonsense> and <broken",
            "is ignored", "Done.", "}", "}", "new base WOTSIT_TY {", "singular: wotsit",
            "invent-source-text: *BAD", "terms: wonky", "instance: a = B = $Z", "}"];
        foreach (var c in commands)
        {
            Str.Clear(cmd);
            f.WriteTo(cmd, "%s", c);
            NeptuneFiles.ReadCommand(m, cmd, null);
        }
        DumpAll();
        Templates();
        Heading("dimension errors");
        var l = Kinds.NewBase(m, Fed("length"), m.KValue);
        KindsBehaviour.ConvertToUnit(m, l);
        var a = Kinds.NewBase(m, Fed("area"), m.KValue);
        KindsBehaviour.ConvertToUnit(m, a);
        KindsDimensions.DimSetMultiplication(m, l, l, a);
        KindsDimensions.DimSetMultiplication(m, l, l, a);
        KindsDimensions.DimSetMultiplication(m, l, a, l);
        KindsDimensions.DimSetMultiplication(m, Kinds.UnaryCon(m, m.ConListOf!, l), l, a);
        KindsDimensions.DimSetMultiplication(m, m.KText, l, a);
        KindsDimensions.DimSetSubtraction(m, l, a, l);
        KindsDimensions.DimSetSubtraction(m, m.KText, a, l);
        KindsDimensions.DimSetSubtraction(m, Kinds.UnaryCon(m, m.ConListOf!, l), a, l);
        var sc = KindsScalings.New(true, KindsScalings.LpScaledUp, 10, 1.0, 0, 0.0);
        KindsScalings.DetermineM(m, ref sc, null, true, false, false);
        KindsScalings.DetermineM(m, ref sc, sc, false, false, true);
        KindsScalings.Describe(f, f.StdOut, sc);
        P("\n");
        P("problem count %d\n", f.Errors.ProblemCount);
        P("-- load missing.neptune\n");
        NeptuneFiles.Load(m, Filenames.FromText(Str.Literal("missing.neptune")));
        P("not reached\n");
    }
}
