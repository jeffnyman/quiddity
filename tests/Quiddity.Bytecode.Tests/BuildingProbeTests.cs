using System.Text;
using Quiddity.Arch;
using Quiddity.Building;
using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Bytecode.Tests;

/// <summary>
/// Reproduces, call by call, the oracle probe <c>Data/building-probe.c</c>, which
/// exercises building Chapters 1 and 3 in the reference build of <c>inter</c>: the
/// standard primitives, the large-scale structure of a tree, architectural constants,
/// package types, pragmas and origins, modules and submodules, Inter names and their
/// memos, hierarchy locations and attachment points, packaging (with its debugging log),
/// function bodies and code production, and value holsters, ending with the whole tree
/// written as textual Inter. The transcripts (standard output, standard error and the
/// debugging log together) must be identical.
/// </summary>
public sealed class BuildingProbeTests
{
    private static readonly string DataDirectory =
        Path.Combine(FindRepositoryRoot(), "tests", "Quiddity.Bytecode.Tests", "Data");

    private readonly FoundationModule f;
    private readonly TextStream o;
    private readonly WordsModule w;
    private readonly ArchModule arch;
    private readonly BytecodeModule m;
    private readonly BuildingModule b;

    private InterTree I = null!;

    public BuildingProbeTests()
    {
        o = Streams.NewInMemory();
        f = new FoundationModule(o, o, new ToolIdentity("inter", "inter", "", "", "")) { PlatformName = "linux" };
        w = new WordsModule(f);
        arch = new ArchModule(f);
        m = new BytecodeModule(f);
        b = new BuildingModule(m, w);
        f.DebugLog = o;
        Streams.EnableDebugging(o);
    }

    private static TextStream T(string s) => Str.NewFromWideString(s);

    private static int B(bool x) => x ? 1 : 0;

    private void P(string format, params ReadOnlySpan<object?> args) => f.WriteTo(o, format, args);

    private void Section(string name) => P("\n== %s\n", name);

    [Fact]
    public void PrimitivesMatchOracleTranscript()
    {
        PrimitiveTests();
        Compare("building-primitives-oracle.txt");
    }

    [Fact]
    public void TreeMatchesOracleTranscript()
    {
        RunTree("32");
        Compare("building-tree-oracle.txt");
    }

    [Fact]
    public void Tree16MatchesOracleTranscript()
    {
        RunTree("16d");
        Compare("building-tree16-oracle.txt");
    }

    private void RunTree(string archName)
    {
        StructureTests(archName);
        NameTests();
        HierarchyTests();
        CodeTests();
        FinalDump();
    }

    // ------------------------------------------------------------------------

    private void PrimitiveTests()
    {
        Section("show primitives");
        Primitives.ShowPrimitives(f, o);
        Section("primitive table");
        for (uint bip = 1; bip <= Primitives.ExternalcallBip; bip++)
        {
            P("%d %S terms=%d code=%d cats:", (int)bip, Primitives.BipToName(bip),
                Primitives.TermCount(bip), B(Primitives.TakesCodeBlocks(bip)));
            for (var i = 0; i < Primitives.TermCount(bip); i++)
                P(" %d", Primitives.TermCategory(bip, i));
            P(" back=%d\n", (int)Primitives.NameToBip(Primitives.BipToName(bip)));
        }
        P("name 0: %S, name 98: %S, name 200: %S\n", Primitives.BipToName(0),
            Primitives.BipToName(98), Primitives.BipToName(200));
        P("BIP of !nosuch: %d, of plus: %d\n", (int)Primitives.NameToBip(T("!nosuch")),
            (int)Primitives.NameToBip(T("plus")));
        P("xbip: terms=%d cat=%d code=%d\n", Primitives.TermCount(10005),
            Primitives.TermCategory(10005, 1), B(Primitives.TakesCodeBlocks(10005)));
        for (var a = 0; a <= 7; a++)
        {
            P("arity %d: too great=%d", a, B(Primitives.ArityTooGreatForIndirection(a)));
            if (a <= 6)
            {
                var r = Primitives.BipForIndirectCallReturningValue(a);
                var v = Primitives.BipForVoidIndirectCall(a);
                P(" indirect=%S (%d %d) void=%S (%d %d)", Primitives.BipToName(r),
                    B(Primitives.IsBipForIndirectCallReturningValue(r)),
                    B(Primitives.IsBipForVoidIndirectCall(r)),
                    Primitives.BipToName(v),
                    B(Primitives.IsBipForIndirectCallReturningValue(v)),
                    B(Primitives.IsBipForVoidIndirectCall(v)));
            }
            if (a >= 2 && a <= 5)
            {
                var msg = Primitives.BipForMessageSend(a);
                P(" message=%S", Primitives.BipToName(msg));
            }
            P("\n");
        }
    }

    // ------------------------------------------------------------------------

    private void ShowIname(string what, InterName iname)
    {
        P("%s: %n", what, iname);
        var tr = InterNames.GetTranslation(iname);
        P(" -> %S", InterNames.ToText(iname));
        P(" [translation %S]", tr);
        var R = InterNames.Location(iname);
        P(" in ");
        if (R is not null) f.Log("$X", R);
        else P("nowhere");
        P("\n");
    }

    private void ShowRequest(string what, PackageRequest R)
    {
        P("%s: ", what);
        f.Log("$X", R);
        P(" type %S incarnate=%d\n", InterSymbol.Identifier(R.EventualType), B(R.ActualPackage is not null));
    }

    private void StructureTests(string archName)
    {
        Section("begin new tree");
        I = InterTree.New(m);
        LargeScale.BeginNewTree(I);
        P("main if exists: %d\n", B(LargeScale.MainPackageIfItExists(I) is not null));
        var M = LargeScale.MainPackage(I);
        P("main: ");
        f.Log("$6\n", M);
        P("connectors if exists: %d\n", B(LargeScale.ConnectorsPackageIfItExists(I) is not null));
        P("architecture if exists: %d\n", B(LargeScale.ArchitecturePackageIfItExists(I) is not null));
        P("packaging at: ");
        f.Log("$5\n", Packaging.At(I));
        P("enclosure: ");
        f.Log("$X\n", Packaging.Enclosure(I));

        Section("architecture");
        var A = arch.Architectures.FromCodename(T(archName));
        LargeScale.MakeArchitecturalDefinitions(I, A);
        string[] names = ["WORDSIZE", "NULL", "self", "Object", "#classes_table",
            "nosuch", "DEBUG", "TARGET_ZCODE", "TARGET_GLULX", "Routine"];
        foreach (var n in names)
        {
            var S = LargeScale.ArchitecturalSymbol(I, T(n));
            P("architectural %s: %S\n", n, S is not null ? InterSymbol.Identifier(S) : T("-"));
        }
        var W = LargeScale.FindArchitecturalSymbol(I, T("WORDSIZE"));
        P("veneer WORDSIZE before: %d\n", B(LargeScale.IsVeneerSymbol(W)));
        foreach (var n in names)
        {
            var S = LargeScale.FindArchitecturalSymbol(I, T(n));
            P("find %s: %S veneer=%d\n", n, S is not null ? InterSymbol.Identifier(S) : T("-"),
                B(LargeScale.IsVeneerSymbol(S)));
        }
        var again = LargeScale.FindArchitecturalSymbol(I, T("self"));
        P("self again: %S\n", InterSymbol.Identifier(again));
        P("veneer WORDSIZE after: %d\n", B(LargeScale.IsVeneerSymbol(W)));
        var ws = LargeScale.FindSymbolInTree(I, T("WORDSIZE"));
        P("find in tree WORDSIZE: %S\n", ws is not null ? InterSymbol.Identifier(ws) : T("-"));

        Section("connectors");
        var C = LargeScale.EnsureConnectorsPackage(I);
        f.Log("$6\n", C);
        P("connectors scope: %d\n", B(LargeScale.ConnectorsScope(I) is not null));
        P("main scope: %d\n", B(LargeScale.MainScope(I) is not null));

        Section("package types");
        string[] ptypes = ["_plain", "_code", "_linkage", "_function", "_new", "_plain"];
        foreach (var pt in ptypes)
        {
            var sym = LargeScale.PackageType(I, T(pt));
            P("%s: %S enclosing=%d\n", pt, InterSymbol.Identifier(sym), B(LargeScale.PackageTypeEnclosing(sym)));
        }
        P("enclosing NULL: %d\n", B(LargeScale.PackageTypeEnclosing(null)));

        Section("pragmas and origins");
        LargeScale.EmitPragma(I, T("Inform6"), T("$MAX_STATIC_DATA=180000"));
        LargeScale.EmitPragma(I, T("target"), T("other"));
        string[] fns = ["a.i6t", "b.i6t", "a.i6t", "a.i6t", "-", "", "c/d.i6t", "b.i6t"];
        foreach (var fn in fns)
        {
            var orig = Origins.FilenameToOrigin(I, T(fn));
            P("origin of '%s': %S\n", fn, orig is not null ? InterSymbol.Identifier(orig) : T("-"));
        }

        Section("modules");
        var s1 = LargeScale.RegisterSubmoduleIdentity(b, T("properties"));
        var s2 = LargeScale.RegisterSubmoduleIdentity(b, T("kinds"));
        var s3 = LargeScale.RegisterSubmoduleIdentity(b, T("properties"));
        P("same identity: %d %d\n", B(s1 == s3), B(s1 == s2));
        var g1 = LargeScale.GenericSubmodule(I, s1);
        var g2 = LargeScale.GenericSubmodule(I, s1);
        var g3 = LargeScale.SynopticSubmodule(I, s2);
        var g4 = LargeScale.CompletionSubmodule(I, s1);
        P("same request: %d\n", B(g1 == g2));
        ShowRequest("generic properties", g1);
        ShowRequest("synoptic kinds", g3);
        ShowRequest("completion properties", g4);
        var MR = LargeScale.ModuleRequest(I, T("generic"));
        var MR2 = LargeScale.ModuleRequest(I, T("generic"));
        P("same module: %d\n", B(MR == MR2));
        var MX = LargeScale.ModuleRequest(I, T("extra"));
        var x1 = LargeScale.RequestSubmoduleOf(I, MX, s2);
        ShowRequest("extra kinds", x1);
        Packaging.Incarnate(g1);
        ShowRequest("generic properties incarnate", g1);
        P("text literal type: ");
        var tlt = LargeScale.TextLiteralType(I);
        InterTypes.WriteType(o, tlt);
        P("\n");
        var tlt2 = LargeScale.TextLiteralType(I);
        P("again: ");
        InterTypes.WriteType(o, tlt2);
        P("\n");
    }

    // ------------------------------------------------------------------------

    private void NameTests()
    {
        Section("inames");
        var Pk = LargeScale.GenericSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, T("names")));
        var a = InterNames.ExplicitlyNamed(T("alpha"), Pk);
        ShowIname("explicit", a);
        var a2 = InterNames.ExplicitlyNamed(T("alpha"), Pk);
        ShowIname("explicit again", a2);
        var genM = InterNames.MultipleUseGenerator(null, T("thing"), null);
        var m1 = InterNames.GeneratedIn(genM, -1, Wordings.EmptyWording, Pk);
        var m2 = InterNames.GeneratedIn(genM, -1, Wordings.EmptyWording, Pk);
        var m3 = InterNames.GeneratedIn(genM, 17, Wordings.EmptyWording, Pk);
        ShowIname("multiple 1", m1);
        ShowIname("multiple 2", m2);
        ShowIname("multiple fixed", m3);
        var genP = InterNames.MultipleUseGenerator(T("PX_"), null, null);
        var genS = InterNames.MultipleUseGenerator(null, null, T("_SX"));
        var d1 = InterNames.Derived(genP, m1, Wordings.EmptyWording);
        var d2 = InterNames.Derived(genS, a, Wordings.EmptyWording);
        ShowIname("derived prefix", d1);
        ShowIname("derived suffix", d2);
        var longn = InterNames.ExplicitlyNamed(T("a_very_long_name_indeed_which_goes_on_and_on"), Pk);
        var d3 = InterNames.Derived(genP, longn, Wordings.EmptyWording);
        ShowIname("derived long", d3);

        Section("memos");
        var W1 = w.Feeds.FeedCString("the Blue Lagoon of Doom");
        var W2 = w.Feeds.FeedCString("supercalifragilisticexpialidociousandthensome word "
            + "another thing here which runs on past thirty two characters");
        var W3 = w.Feeds.FeedCString("x-ray, 17 \"quoted\" (bracket)");
        var n1 = InterNames.ExplicitlyNamedWithMemo(T("I"), Pk, W1, 28);
        ShowIname("memo 1", n1);
        var n2 = InterNames.ExplicitlyNamedWithMemo(T("K"), Pk, W2, 28);
        ShowIname("memo 2", n2);
        var n3 = InterNames.ExplicitlyNamedWithMemo(T("long_stem_here"), Pk, W1, 18);
        ShowIname("memo 3", n3);
        var n4 = InterNames.GeneratedIn(genM, -1, W3, Pk);
        ShowIname("memo 4", n4);
        var n5 = InterNames.ExplicitlyNamedWithMemo(T("Q"), Pk, W3, 10);
        ShowIname("memo 5", n5);

        Section("iname operations");
        P("defined: %d\n", B(InterNames.IsDefined(a)));
        InterNames.SetFlag(a, InterSymbol.MakeNameUniqueIsymf);
        InterNames.ClearFlag(a, InterSymbol.MakeNameUniqueIsymf);
        InterNames.SetTranslation(m1, T("TRANSLATED"));
        ShowIname("translated", m1);
        InterNames.AnnotateI(a, SymbolAnnotation.CArrayAddressIann, 42);
        InterNames.AnnotateB(m2, SymbolAnnotation.PrivateIann, 1);
        P("annotations: %d %d\n", InterNames.ReadAnnotation(a, SymbolAnnotation.CArrayAddressIann),
            B(InterNames.ReadAnnotationB(m2, SymbolAnnotation.PrivateIann)));
        InterNames.AnnotateW(m3, SymbolAnnotation.AppendIann, W1);
        P("scope of a: ");
        f.Log("$4\n", InterNames.Scope(a));
        P("housed in function: %d\n", B(Packaging.HousedInFunction(I, a)));
        var fn = Packaging.Function(I, InterNames.ExplicitlyNamed(T("my_fn"), Pk), T("MyFn"));
        ShowIname("function", fn);
        P("housed in function: %d\n", B(Packaging.HousedInFunction(I, fn)));
        var fn2 = Packaging.Function(I, InterNames.ExplicitlyNamed(T("other_fn"), Pk), null);
        ShowIname("function 2", fn2);
        var dt = Packaging.DatumText(I, InterNames.ExplicitlyNamed(T("my_data"), Pk), T("DATUM"));
        ShowIname("datum", dt);
        var w1 = Packaging.MakeInameWithin(Pk, T("stem"));
        var w2 = Packaging.MakeInameWithin(Pk, T("stem"));
        var w3 = Packaging.MakeInameWithin(Pk, T("other"));
        ShowIname("within 1", w1);
        ShowIname("within 2", w2);
        ShowIname("within 3", w3);
        var plug = InterNames.ExplicitlyNamedPlug(I, T("ExternalThing"));
        ShowIname("plug", plug);
    }

    // ------------------------------------------------------------------------

    private void HierarchyTests()
    {
        Section("hierarchy");
        var sid = LargeScale.RegisterSubmoduleIdentity(b, T("hl"));
        var HP = LargeScale.GenericSubmodule(I, sid);
        var inHp = LocationRequirements.ThisPackage(HP);
        HierarchyLocations.Con(I, 1, T("HL_CONSTANT"), inHp);
        HierarchyLocations.Ctr(I, 2, T("HL_TRANSLATED"), Translation.To(T("HL_TR")), inHp);
        HierarchyLocations.Fun(I, 3, T("hl_fn"), Translation.To(T("HlFn")), inHp);
        HierarchyLocations.Dat(I, 4, T("hl_datum"), Translation.To(T("HlDatum")), inHp);
        HierarchyLocations.Con(I, 5, T("HL_PLUG"), LocationRequirements.Plug());
        HierarchyLocations.Con(I, 6, T("HL_ARCH"), LocationRequirements.ArchitecturalPackage(I));
        HierarchyLocations.Con(I, 7, T("HL_GENERIC"), LocationRequirements.GenericSubmodule(I, sid));
        HierarchyLocations.Con(I, 8, T("HL_SYNOPTIC"), LocationRequirements.SynopticSubmodule(I, sid));
        HierarchyLocations.Con(I, 9, T("HL_COMPLETION"), LocationRequirements.CompletionSubmodule(I, sid));
        HierarchyLocations.Ctr(I, 10, T("HL_UNIQUE"), Translation.Uniqued(), inHp);
        HierarchyLocations.Ctr(I, 11, T("HL_TO_UNIQUE"), Translation.ToUniqued(T("HLU")), inHp);
        for (var id = 1; id <= 11; id++)
        {
            var iname = HierarchyLocations.Iname(I, id);
            var what = Str.New();
            f.WriteTo(what, "HL %d", id);
            P("%S: ", what);
            ShowIname("", iname);
            var again = HierarchyLocations.Iname(I, id);
            P("  same again: %d\n", B(again == iname));
        }
        var byName = HierarchyLocations.NameToIname(I, T("HL_CONSTANT"));
        P("by name: %d\n", B(byName == HierarchyLocations.Iname(I, 1)));
        P("unknown name: %d\n", B(HierarchyLocations.NameToIname(I, T("HL_NOSUCH")) is not null));
        var f1 = HierarchyLocations.FindByName(I, T("HL_TRANSLATED"))!;
        ShowIname("find existing", f1);
        var f2 = HierarchyLocations.FindByName(I, T("NewExtern"))!;
        ShowIname("find new", f2);
        var f3 = HierarchyLocations.FindByName(I, T("NewExtern"));
        P("find again same: %d\n", B(f2 == f3));
        var f4 = HierarchyLocations.FindByImpliedName(I, T("Implied"), T("MyKit"))!;
        ShowIname("implied", f4);
        var f5 = HierarchyLocations.FindByImpliedName(I, T("HL_CONSTANT"), T("MyKit"))!;
        ShowIname("implied existing", f5);

        Section("hierarchy in packages");
        var pt = LargeScale.PackageType(I, T("_thing"));
        var anyThing = LocationRequirements.AnyPackageOfType(T("_thing"));
        HierarchyLocations.Con(I, 20, T("thing_id"), anyThing);
        HierarchyLocations.Ctr(I, 21, T("thing_tr"), Translation.To(T("ThingTR")), anyThing);
        HierarchyLocations.Fun(I, 22, T("thing_fn"), Translation.To(T("ThingFn")), anyThing);
        HierarchyLocations.Ctr(I, 23, T("thing_gen"), Translation.Generate(T("TG")), anyThing);
        HierarchyLocations.Ctr(I, 24, T("thing_pre"), Translation.Prefix(T("Pre_")), anyThing);
        HierarchyLocations.Ctr(I, 25, T("thing_suf"), Translation.Suffix(T("_Suf")), anyThing);
        HierarchyLocations.Ctr(I, 26, T("thing_imp"), Translation.Imposed(), anyThing);
        HierarchyLocations.Ctr(I, 27, T(""), Translation.To(T("EmptyAccess")), anyThing);
        HierarchyLocations.Ctr(I, 28, T("thing_gen_u"), Translation.Generate(T("TGU")), anyThing);
        HierarchyLocations.Pkg(I, 29, T("thing_sub"), T("_subthing"), anyThing);
        HierarchyLocations.Pkg(I, 30, T("encl_sub"), T("_esub"), LocationRequirements.AnyEnclosure());
        HierarchyLocations.Ctr(I, 31, T("encl_name"), Translation.Same(), LocationRequirements.AnyEnclosure());
        var TP = Packaging.Request(I, InterNames.ExplicitlyNamed(T("thing1"), HP), pt);
        var TP2 = Packaging.Request(I, InterNames.ExplicitlyNamed(T("thing2"), HP), pt);
        var W = w.Feeds.FeedCString("golden key");
        var i20 = HierarchyLocations.MakeInameIn(I, 20, TP);
        ShowIname("make in", i20);
        var i21 = HierarchyLocations.MakeInameWithMemo(I, 21, TP, W);
        ShowIname("with memo", i21);
        var i22 = HierarchyLocations.MakeInameIn(I, 22, TP);
        ShowIname("function", i22);
        var i23 = HierarchyLocations.MakeInameWithMemoAndValue(I, 23, TP, W, 5);
        ShowIname("generated value", i23);
        var i23b = HierarchyLocations.MakeInameWithMemo(I, 23, TP2, W);
        ShowIname("generated", i23b);
        var i23c = HierarchyLocations.MakeInameWithShorterMemo(I, 23, TP2, W);
        ShowIname("generated shorter", i23c);
        var i23d = HierarchyLocations.MakeInameWithShorterMemoAndValue(I, 23, TP2, W, 9);
        ShowIname("generated shorter value", i23d);
        var i24 = HierarchyLocations.DeriveInameIn(I, 24, i20, TP);
        ShowIname("derived prefix", i24);
        var i25 = HierarchyLocations.DeriveInameInTranslating(I, 25, i21, TP);
        ShowIname("derived suffix translating", i25);
        var i25b = HierarchyLocations.DeriveInameInTranslating(I, 25, i20, TP2);
        ShowIname("derived suffix translating untranslated", i25b);
        var i26 = HierarchyLocations.MakeInameWithSpecificTranslation(I, 26, T("Imposed_Name"), TP);
        ShowIname("imposed", i26);
        var i27 = HierarchyLocations.MakeInameIn(I, 27, TP2);
        ShowIname("empty access", i27);
        var i28 = HierarchyLocations.MakeInameWithMemo(I, 28, TP2, W);
        ShowIname("generated with memo", i28);
        var sub = HierarchyLocations.Subpackage(I, 29, TP);
        ShowRequest("subpackage", sub);
        var esub = HierarchyLocations.Subpackage(I, 30, TP);
        ShowRequest("enclosure subpackage", esub);
        var i31 = HierarchyLocations.MakeInameIn(I, 31, HP);
        ShowIname("enclosure name", i31);
        P("HL 20 by id: %S\n", HierarchyLocations.IdToHL(I, 20).AccessName);
        P("HL thing_id by name: %d\n", B(HierarchyLocations.NameToHL(I, T("thing_id")) is not null));

        Section("attachment points");
        HierarchyLocations.Att(I, 0, T("att"), T("_attached"), LocationRequirements.LocalSubmodule(sid));
        var a1 = HierarchyLocations.AttachNewPackage(I, null, null, 0);
        ShowRequest("attached 1", a1);
        var a2 = HierarchyLocations.AttachNewPackage(I, null, null, 0);
        ShowRequest("attached 2", a2);
        var MX = LargeScale.ModuleRequest(I, T("extra"));
        var a3 = HierarchyLocations.AttachNewPackage(I, MX, null, 0);
        ShowRequest("attached 3", a3);
        HierarchyLocations.Att(I, 0, T("exact"), T("_attached"), LocationRequirements.ThisPackage(TP));
        var a4 = HierarchyLocations.AttachNewPackage(I, null, null, 0);
        ShowRequest("attached 4", a4);
        HierarchyLocations.Att(I, 0, T("typed"), T("_attached"), LocationRequirements.AnyPackageOfType(T("_thing")));
        var a5 = HierarchyLocations.AttachNewPackage(I, null, TP2, 0);
        ShowRequest("attached 5", a5);
        var a6 = HierarchyLocations.AttachNewPackage(I, null, TP2, 0);
        ShowRequest("attached 6", a6);
        Packaging.Incarnate(a6);
        ShowRequest("attached 6 incarnate", a6);
    }

    // ------------------------------------------------------------------------

    private void CodeTests()
    {
        var kValue = b.KValue;

        Section("constants");
        var Pk = LargeScale.GenericSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, T("code")));
        var c1 = InterNames.ExplicitlyNamed(T("ONE"), Pk);
        Produce.NumericConstant(I, c1, kValue, 1);
        var c2 = InterNames.ExplicitlyNamed(T("BIG"), Pk);
        Produce.NumericConstant(I, c2, null, 0x7fffffff);
        var c3 = InterNames.ExplicitlyNamed(T("ALIAS"), Pk);
        Produce.SymbolConstant(I, c3, kValue, InterNames.ToSymbol(c1));
        P("ONE defined: %d\n", B(InterNames.IsDefined(c1)));

        Section("function");
        f.DebuggingLog.SetAspect(b.PackagingDA, true);
        var fn = Packaging.Function(I, InterNames.ExplicitlyNamed(T("demo_fn"), Pk), T("Demo"));
        var body = Produce.FunctionBody(I, out var save, fn);
        f.DebuggingLog.SetAspect(b.PackagingDA, false);
        P("body: ");
        f.Log("$6\n", body);
        P("open: %d level %d\n", B(Produce.FunctionBodyIsOpen(I)), Produce.Level(I));
        var x = Produce.Local(I, kValue, T("x"), T("the x"));
        var y = Produce.Local(I, null, T("y"), null);
        var z = Produce.Local(I, null, T("x"), T(""));
        P("locals: %S %S %S\n", InterSymbol.Identifier(x), InterSymbol.Identifier(y), InterSymbol.Identifier(z));
        P("local exists x: %d nosuch: %d\n", B(Produce.LocalExists(I, T("x")) is not null),
            B(Produce.LocalExists(I, T("nosuch")) is not null));
        var L1 = Produce.ReserveLabel(I, T("loop"));
        var L2 = Produce.ReserveLabel(I, T(".loop"));
        var L3 = Produce.ReserveLabel(I, T(".exit"));
        P("labels: %S %S same=%d\n", InterSymbol.Identifier(L1), InterSymbol.Identifier(L3), B(L1 == L2));

        Produce.PlaceLabel(I, L1);
        Produce.InvPrimitive(I, Primitives.StoreBip);
        Produce.Down(I);
        Produce.RefSymbol(I, kValue, x);
        Produce.Val(I, kValue, InterValuePairs.Number(10));
        Produce.Up(I);
        Produce.InvPrimitive(I, Primitives.IfBip);
        Produce.Down(I);
        Produce.InvPrimitive(I, Primitives.GtBip);
        Produce.Down(I);
        Produce.ValSymbol(I, kValue, x);
        Produce.ValIname(I, kValue, c1);
        Produce.Up(I);
        Produce.Code(I);
        Produce.Down(I);
        Produce.InvPrimitive(I, Primitives.PrintBip);
        Produce.Down(I);
        Produce.ValText(I, T("Hello \"world\"\n"));
        Produce.Up(I);
        Produce.InvPrimitive(I, Primitives.PrintcharBip);
        Produce.Down(I);
        Produce.ValChar(I, 'A');
        Produce.Up(I);
        Produce.InvPrimitive(I, Primitives.PrintnumberBip);
        Produce.Down(I);
        Produce.ValReal(I, 3.25);
        Produce.Up(I);
        Produce.InvPrimitive(I, Primitives.PrintnumberBip);
        Produce.Down(I);
        Produce.ValRealFromText(I, T("$+1.5e3"));
        Produce.Up(I);
        Produce.InvPrimitive(I, Primitives.PrintdwordBip);
        Produce.Down(I);
        Produce.ValDword(I, T("xyzzy"));
        Produce.Up(I);
        Produce.InvPrimitive(I, Primitives.JumpBip);
        Produce.Down(I);
        Produce.Lab(I, L3);
        Produce.Up(I);
        Produce.Up(I);
        Produce.Up(I);
        P("level now %d\n", Produce.Level(I));
        Produce.InvPrimitive(I, Primitives.WhileBip);
        Produce.Down(I);
        Produce.ValNothing(I);
        Produce.Code(I);
        Produce.Down(I);
        Produce.Push(I, c1);
        Produce.Pull(I, c2);
        Produce.Rtrue(I);
        P("level inside %d\n", Produce.Level(I));
        Produce.SetLevelToCurrentCodeBlockPlus(I, 1);
        P("level reset %d\n", Produce.Level(I));
        Produce.Up(I);
        Produce.Up(I);
        Produce.InvCallIname(I, fn);
        Produce.Down(I);
        Produce.Val(I, kValue, InterValuePairs.Number(1));
        Produce.Up(I);
        Produce.InvIndirectCall(I, 2);
        Produce.Down(I);
        Produce.ValIname(I, kValue, fn);
        Produce.Val(I, kValue, InterValuePairs.Number(2));
        Produce.Val(I, kValue, InterValuePairs.Number(3));
        Produce.Up(I);
        Produce.InvAssembly(I, T("@nop"));
        Produce.InvAssembly(I, T("@add"));
        Produce.Down(I);
        Produce.Val(I, kValue, InterValuePairs.Number(1));
        Produce.Val(I, kValue, InterValuePairs.Number(2));
        Produce.AssemblyMarker(I, AssemblyInstruction.AsmArrowAsmmarker);
        Produce.RefSymbol(I, kValue, y);
        Produce.AssemblyMarker(I, AssemblyInstruction.AsmRtrueAsmmarker);
        Produce.Up(I);
        Produce.InvPrimitive(I, Primitives.SequentialBip);
        Produce.Down(I);
        Produce.Evaluation(I);
        Produce.Down(I);
        Produce.Val(I, kValue, InterValuePairs.Number(5));
        Produce.Up(I);
        Produce.Reference(I);
        Produce.Down(I);
        Produce.RefSymbol(I, kValue, y);
        Produce.Up(I);
        Produce.Up(I);
        Produce.Cast(I, null, null);
        Produce.Provenance(I, Provenance.AtFileAndLine(T("demo.i6t"), 12));
        Produce.PlaceLabel(I, L3);
        Produce.Rfalse(I);
        P("level end %d\n", Produce.Level(I));
        P("start bookmark: ");
        f.Log("$5\n", Produce.FunctionBodyStartBookmark(I));
        Produce.EndFunctionBody(I);
        Packaging.Exit(I, save);
        P("open after: %d\n", B(Produce.FunctionBodyIsOpen(I)));

        Section("function without save");
        var fn2 = Packaging.Function(I, InterNames.ExplicitlyNamed(T("bare_fn"), Pk), null);
        var save2 = Packaging.EnterHomeOf(fn2);
        Produce.FunctionBody(I, fn2);
        Produce.InvPrimitive(I, Primitives.ReturnBip);
        Produce.Down(I);
        Produce.Val(I, kValue, InterValuePairs.Number(7));
        Produce.Up(I);
        Produce.EndFunctionBody(I);
        Packaging.Exit(I, save2);

        Section("bubbles and subpackages");
        var s3 = Packaging.Enter(Pk);
        var bubble = Packaging.Bubble(I);
        P("bubble: ");
        f.Log("$5\n", bubble);
        var sp = Produce.MakeSubpackage(Packaging.At(I)!, T("subby"), LargeScale.PackageType(I, T("_plain")));
        f.Log("$6\n", sp);
        Produce.Comment(I, T("A comment here."));
        Packaging.Exit(I, s3);
        P("baseline of at: %d\n", (int)Produce.Baseline(Packaging.At(I)));
        P("baseline of NULL: %d\n", (int)Produce.Baseline(null));

        Section("holsters");
        var VH = Holsters.New(Holsters.InterDataVhmode);
        P("allowed: %d\n", B(Holsters.ValuePairAllowed(VH)));
        var p0 = Holsters.UnholsterToPair(VH);
        P("unholstered default: %08x %08x provided %d\n", (int)p0.DataFormat, (int)p0.DataContent, VH.VhmodeProvided);
        var VH2 = Holsters.New(Holsters.InterVoidVhmode);
        P("allowed void: %d\n", B(Holsters.ValuePairAllowed(VH2)));
        Holsters.HolsterPair(VH2, InterValuePairs.Number(99));
        var p1 = Holsters.UnholsterToPair(VH2);
        P("unholstered: %08x %08x provided %d\n", (int)p1.DataFormat, (int)p1.DataContent, VH2.VhmodeProvided);
        var VH3 = Holsters.New(Holsters.InterValVhmode);
        P("allowed val: %d\n", B(Holsters.ValuePairAllowed(VH3)));
        var fn3 = Packaging.Function(I, InterNames.ExplicitlyNamed(T("holster_fn"), Pk), null);
        Produce.FunctionBody(I, out var save3, fn3);
        Holsters.HolsterPair(VH3, InterValuePairs.Number(12));
        Holsters.UnholsterToCodeVal(I, VH3);
        P("provided after code val: %d\n", VH3.VhmodeProvided);
        Holsters.UnholsterToCodeVal(I, VH3);
        var VH4 = Holsters.New(Holsters.InterValVhmode);
        Holsters.UnholsterToCodeVal(I, VH4);
        P("provided after default code val: %d\n", VH4.VhmodeProvided);
        Produce.EndFunctionBody(I);
        Packaging.Exit(I, save3);
    }

    private void FinalDump()
    {
        Section("textual inter");
        TextualInter.Write(o, I, null);
        Section("primitives indexed");
        Primitives.IndexPrimitivesInTree(I);
        var pr = Primitives.FromBip(I, Primitives.PlusBip);
        P("plus: %S bip %d\n", InterSymbol.Identifier(pr), (int)Primitives.ToBip(I, pr));
        var dn = Primitives.DeclareOneNamed(I, Packaging.At(I)!, T("!nosuch"));
        P("declare nosuch: %d\n", B(dn is not null));
    }

    // ------------------------------------------------------------------------

    private void Compare(string oracle)
    {
        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(DataDirectory, oracle)));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(o));
        Assert.Equal(expected, actual);
    }

    private static string FindRepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "Quiddity.slnx")))
                return dir.FullName;
        throw new DirectoryNotFoundException("could not find the repository root (Quiddity.slnx)");
    }
}
