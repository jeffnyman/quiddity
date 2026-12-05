using System.Text;
using Quiddity.Building;
using Quiddity.Foundation;

namespace Quiddity.Bytecode.Tests;

/// <summary>
/// Reproduces, call by call, the oracle probe <c>Data/bytecode-probe.c</c>, which
/// exercises the core of the bytecode module (Chapters 1 to 3) in the reference build of
/// <c>inter</c>: version numbers, binary words and headers, the warehouse, packages,
/// symbols tables, wiring, plugs and sockets, annotations, value pairs, data types, node
/// placement and the growth of warehouse rooms, errors and their locations, and textual
/// symbol lookup. The transcripts (standard output, standard error and the debugging log
/// together) must be identical.
/// </summary>
public sealed class BytecodeProbeTests : IDisposable
{
    private static readonly string RepositoryRoot = FindRepositoryRoot();

    private static readonly string DataDirectory =
        Path.Combine(RepositoryRoot, "tests", "Quiddity.Bytecode.Tests", "Data");

    private readonly FoundationModule f;
    private readonly TextStream o;
    private readonly BytecodeModule m;
    private readonly string scratchDirectory;
    private readonly Pathname scratch;

    private InterTree I = null!;
    private InterSymbol ptypePlain = null!, ptypeCode = null!, ptypeLinkage = null!;
    private InterPackage mainP = null!, aP = null!, bP = null!, cP = null!;
    private InterTreeNode dummyInA = null!;

    public BytecodeProbeTests()
    {
        o = Streams.NewInMemory();
        f = new FoundationModule(o, o, new ToolIdentity("inter", "inter", "", "", "")) { PlatformName = "linux" };
        m = new BytecodeModule(f);
        f.DebugLog = o;
        Streams.EnableDebugging(o);
        scratchDirectory = Path.Combine(Path.GetTempPath(), "quiddity-bytecode-probe-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(scratchDirectory);
        scratch = Pathnames.FromText(Str.NewFromWideString(scratchDirectory.Replace('\\', '/')))!;
    }

    public void Dispose() => Directory.Delete(scratchDirectory, true);

    private static TextStream T(string s) => Str.NewFromWideString(s);

    private void P(string format, params ReadOnlySpan<object?> args) => f.WriteTo(o, format, args);

    private void Section(string name) => P("\n== %s\n", name);

    private Filename ScratchFile(string leaf) => Filenames.In(scratch, T(leaf));

    [Fact]
    public void CoreMatchesOracleTranscript()
    {
        VersionTests();
        BinaryWordTests();
        TreeTests();
        SymbolTests();
        WiringTests();
        AnnotationTests();
        PairTests();
        TypeTests();
        PlacementTests();
        ErrorTests();
        Compare("bytecode-oracle.txt");
    }

    // ------------------------------------------------------------------------

    private void VersionTests()
    {
        Section("version");
        var V = InterVersion.Current();
        P("current: %v\n", V);
        InterVersion.ToThreeWords(out var w1, out var w2, out var w3);
        P("words: %d %d %d\n", w1, w2, w3);
        uint[][] cases = [[8, 0, 0], [8, 1, 0], [8, 0, 5], [7, 9, 9], [9, 0, 0], [0, 0, 0]];
        foreach (var c in cases)
        {
            var W = InterVersion.FromThreeWords(f, c[0], c[1], c[2]);
            P("%v readable: %d\n", W, InterVersion.CheckReadable(W));
        }
    }

    private void DumpBytes(Filename F)
    {
        var fh = BinaryFiles.OpenForReading(f, F);
        int c;
        while ((c = fh.Getc()) >= 0) P(" %02x", c);
        BinaryFiles.Close(fh);
    }

    private void BinaryWordTests()
    {
        Section("binary words");
        uint[] vals = [0, 1, 0x7f, 0x80, 0x1fff, 0x2000, 0x3fff, 0x4000, 0x1fffff, 0x200000,
            0x3fffffff, 0x40000000, 0x4000001e, 0x4000001f, 0x40000020, 0xffffffff, 0x12345678];
        foreach (var val in vals)
        {
            var F = ScratchFile("word.bin");
            var fh = BinaryFiles.OpenForWriting(f, F);
            BinaryInter.WriteWord(fh, val);
            BinaryFiles.Close(fh);
            P("%08x ->", val);
            DumpBytes(F);
            fh = BinaryFiles.OpenForReading(f, F);
            var ok = BinaryInter.ReadWord(fh, out var back);
            P(" -> %d %08x\n", ok, back);
            BinaryFiles.Close(fh);
        }
        {
            var F = ScratchFile("text.bin");
            var fh = BinaryFiles.OpenForWriting(f, F);
            BinaryInter.WriteText(fh, Str.NewFromWideString("héllo 中"));
            BinaryFiles.Close(fh);
            P("text ->");
            DumpBytes(F);
            P("\n");
        }
        foreach (var partial in new[] { 0x81, 0xc1, 0xff })
        {
            var F = ScratchFile("partial.bin");
            var fh = BinaryFiles.OpenForWriting(f, F);
            fh.Putc(partial);
            BinaryFiles.Close(fh);
            fh = BinaryFiles.OpenForReading(f, F);
            var ok = BinaryInter.ReadWord(fh, out _);
            P("partial %02x -> %d\n", partial, ok);
            BinaryFiles.Close(fh);
        }
        uint[][] headers =
        [
            [0x696E7472, 0, 8, 0, 0],
            [0x696E7472, 0, 7, 2, 1],
            [0x696E7473, 0, 8, 0, 0],
            [0x696E7472, 1, 8, 0, 0],
        ];
        for (var i = 0; i < 4; i++)
        {
            var F = ScratchFile("header.interb");
            var fh = BinaryFiles.OpenForWriting(f, F);
            foreach (var w in headers[i]) BinaryFiles.WriteInt32(fh, w);
            BinaryFiles.Close(fh);
            var V = BinaryInter.TestFileVersion(f, F);
            P("header %d: test %d version %v null %d\n", i, BinaryInter.TestFile(f, F), V, VersionNumbers.IsNull(V));
        }
        {
            var F = ScratchFile("short.interb");
            var fh = BinaryFiles.OpenForWriting(f, F);
            BinaryFiles.WriteInt32(fh, 0x696E7472);
            BinaryFiles.WriteInt32(fh, 0);
            BinaryFiles.WriteInt32(fh, 8);
            BinaryFiles.Close(fh);
            var V = BinaryInter.TestFileVersion(f, F);
            P("short: test %d null %d\n", BinaryInter.TestFile(f, F), VersionNumbers.IsNull(V));
            P("absent: test %d\n", BinaryInter.TestFile(f, ScratchFile("absent.interb")));
        }
    }

    // ------------------------------------------------------------------------

    private void DescribePackage(InterPackage pack)
    {
        P("package ");
        InterPackage.WriteUrl(o, pack);
        P(": ID %d scope %d (table %d) baseline %d flags %d",
            InterPackage.WarehouseId(pack), InterPackage.Scope(pack)!.ResourceId,
            InterPackage.Scope(pack)!.AllocationId, InterPackage.Baseline(pack), pack.PackageFlags);
        P(" parent ");
        InterPackage.WriteUrl(o, InterPackage.Parent(pack));
        P(" type %S", InterSymbol.Identifier(InterPackage.Type(pack)));
        P(" head %F", InterPackage.Head(pack));
        P(" level %d\n", Inode.GetLevel(InterPackage.Head(pack)));
    }

    private InterPackage? MakePackage(InterPackage? inside, string name, InterSymbol ptype, bool uniquely)
    {
        var IBM = inside is not null ? InterBookmark.AtEndOfThisPackage(inside) : InterBookmark.AtEndOfRoot(I);
        var level = (uint)(inside is not null ? InterPackage.Baseline(inside) + 1 : 0);
        var E = PackageInstruction.New(IBM, T(name), InterTypes.Unchecked(), uniquely, ptype, level, null, out var pack);
        if (E is not null)
        {
            P("error making %s: ", name);
            InterErrors.IssueTo(m, o, E);
            return null;
        }
        DescribePackage(pack!);
        return pack;
    }

    private void TreeTests()
    {
        Section("tree");
        f.DebuggingLog.SetAspect(m.InterMemoryDA, true);
        I = InterTree.New(m);
        f.DebuggingLog.SetAspect(m.InterMemoryDA, false);
        P("tree %d warehouse %d\n", I.AllocationId, I.Housed.AllocationId);
        P("globals ID %d alloc %d, root package ID %d\n",
            InterTree.GlobalScope(I)!.ResourceId, InterTree.GlobalScope(I)!.AllocationId,
            InterTree.RootPackageOf(I)!.ResourceId);
        P("root node %F level %d\n", I.RootNode, Inode.GetLevel(I.RootNode));
        P("root package head %d root %d function %d linkage %d\n",
            InterPackage.Head(I.RootPackage) is null,
            InterPackage.IsARootPackage(I.RootPackage),
            InterPackage.IsAFunctionBody(I.RootPackage),
            InterPackage.IsALinkagePackage(I.RootPackage));
        P("history %d %d\n", InterTree.TestHistory(I, InterTree.CreatedIthbit), InterTree.TestHistory(I, 3));
        InterTree.SetHistory(I, 3);
        P("history %d %08x\n", InterTree.TestHistory(I, 3), I.HistoryBits);
        m.Foundation.Log("globals $4\n", InterTree.GlobalScope(I));

        Section("warehouse");
        var W = InterTree.Warehouse(I);
        for (var i = 0; i < 3; i++)
        {
            var n = InterWarehouse.CreateText(W, null);
            Str.Copy(InterWarehouse.GetText(W, n), T("hello"));
            P("text %d: %S type %d known %d\n", n, InterWarehouse.GetText(W, n),
                InterWarehouse.ResourceTypeCode(W, n), InterWarehouse.KnownTypeCode(W, n));
        }
        var nl = InterWarehouse.CreateNodeList(W, null);
        P("node list %d type %d empty %d\n", nl, InterWarehouse.KnownTypeCode(W, nl),
            InterNodeList.Empty(InterWarehouse.GetNodeList(W, nl)));
        var r = InterWarehouse.CreateResource(W);
        P("bare resource %d type %d text? %d\n", r, InterWarehouse.KnownTypeCode(W, r), InterWarehouse.GetText(W, r) is null);
        P("known 0: %d, known 9999: %d\n", InterWarehouse.KnownTypeCode(W, 0), InterWarehouse.KnownTypeCode(W, 9999));

        Section("packages");
        var globals = InterTree.GlobalScope(I);
        ptypePlain = InterSymbolsTable.SymbolFromNameCreating(globals, T("_plain"));
        ptypeCode = InterSymbolsTable.SymbolFromNameCreating(globals, T("_code"));
        ptypeLinkage = InterSymbolsTable.SymbolFromNameCreating(globals, T("_linkage"));
        f.DebuggingLog.SetAspect(m.InterSymbolsDA, true);
        mainP = MakePackage(null, "main", ptypePlain, false)!;
        f.DebuggingLog.SetAspect(m.InterSymbolsDA, false);
        aP = MakePackage(mainP, "a", ptypePlain, false)!;
        bP = MakePackage(mainP, "b", ptypePlain, false)!;
        cP = MakePackage(aP, "c", ptypeCode, false)!;
        MakePackage(mainP, "a", ptypePlain, true);
        MakePackage(mainP, "a", ptypePlain, true);
        MakePackage(mainP, "b", ptypePlain, false);
        MakePackage(mainP, "abcdefghijklmnopqrstuvwxyz01234", ptypePlain, true);
        MakePackage(mainP, "abcdefghijklmnopqrstuvwxyz01234", ptypePlain, true);
        MakePackage(mainP, "connectors", ptypeLinkage, false);
        foreach (var url in new[] { "/main/a/c", "/main/a", "/main", "main", "/main/zz", "/main/a/c/d", "a", "/", "" })
        {
            var pack = InterPackage.FromUrl(I, T(url));
            P("URL '%s' -> ", url);
            InterPackage.WriteUrl(o, pack);
            P("\n");
        }
        P("main package: ");
        InterPackage.WriteUrl(o, LargeScale.MainPackageIfItExists(I));
        P("\n");
        P("container of c's head: ");
        InterPackage.WriteUrl(o, InterPackage.Container(cP.PackageHead));
        P("\n");
        P("container of main's head: ");
        InterPackage.WriteUrl(o, InterPackage.Container(mainP.PackageHead));
        P("\n");
        InterPackage.SetFlag(aP, InterPackage.MarkPackageFlag);
        InterPackage.SetFlag(bP, InterPackage.MarkPackageFlag | InterPackage.UsedPackageFlag);
        P("flags a %d b %d persistent b %d\n", aP.PackageFlags, bP.PackageFlags, InterPackage.GetPersistentFlags(bP));
        InterPackage.UnmarkAll(m);
        P("after unmark a %d b %d\n", aP.PackageFlags, bP.PackageFlags);
        InterPackage.SetPersistentFlags(bP, 0x1ff);
        P("persistent set b %d\n", bP.PackageFlags);
        InterPackage.ClearFlag(bP, 0x1ff);
        InterPackage.SetPersistentFlags(bP, 0);
        P("cleared b %d\n", bP.PackageFlags);
        f.Log("log $6 and $6\n", cP, null);
    }

    // ------------------------------------------------------------------------

    private void ShowSymbol(InterSymbol? S)
    {
        if (S is null)
        {
            P("(none)\n");
            return;
        }
        P("%S: ID %08x status %08x type %d sort %d defined %d private %d meta %d ",
            InterSymbol.Identifier(S), S.SymbolId, S.SymbolStatus, InterSymbol.GetType(S),
            InterSymbol.SortNumber(S), InterSymbol.IsDefined(S), InterSymbol.Private(S),
            InterSymbol.IsMetadataKey(S));
        InterSymbolsTable.WriteSymbolUrl(o, S);
        P("\n");
    }

    private void SymbolTests()
    {
        Section("symbols");
        var AT = InterPackage.Scope(aP)!;
        for (var i = 1; i <= 7; i++)
        {
            var S = InterSymbolsTable.SymbolFromNameCreating(AT, T("s" + i));
            P("dictionary %d ", AT.SymbolsDictionary is not null);
            ShowSymbol(S);
        }
        ShowSymbol(InterSymbolsTable.SymbolFromName(AT, T("s3")));
        ShowSymbol(InterSymbolsTable.SymbolFromName(AT, T("nosuch")));
        for (var i = 0; i < 3; i++) ShowSymbol(InterSymbolsTable.CreateWithUniqueName(AT, T("s1")));
        for (var i = 0; i < 3; i++)
            ShowSymbol(InterSymbolsTable.CreateWithUniqueName(AT, T("averyveryverylongsymbolnamethatgoeson")));
        P("render: %S\n", InterSymbolsTable.RenderIdentifierUnique(AT, T("s2")));
        P("render: %S\n", InterSymbolsTable.RenderIdentifierUnique(AT, T("fresh")));
        var s3 = InterSymbolsTable.SymbolFromName(AT, T("s3"));
        P("unname s3: %d\n", InterSymbolsTable.Unname(AT, T("s3")));
        P("unname nosuch: %d\n", InterSymbolsTable.Unname(AT, T("nosuch")));
        ShowSymbol(s3);
        ShowSymbol(InterSymbolsTable.SymbolFromName(AT, T("s3")));
        ShowSymbol(InterSymbolsTable.SymbolFromNameCreating(AT, T("s3")));
        var s4 = InterSymbolsTable.SymbolFromName(AT, T("s4"))!;
        InterSymbolsTable.RemoveSymbol(s4);
        ShowSymbol(InterSymbolsTable.SymbolFromId(AT, s4.SymbolId));
        ShowSymbol(InterSymbolsTable.SymbolFromName(AT, T("s4")));
        ShowSymbol(InterSymbolsTable.SymbolFromNameCreatingAtId(AT, T("at40"), InterSymbolsTable.SymbolBaseVal + 40));
        ShowSymbol(InterSymbolsTable.SymbolFromNameCreating(AT, T("after40")));
        ShowSymbol(InterSymbolsTable.SymbolFromNameCreatingAtId(AT, T("at30"), InterSymbolsTable.SymbolBaseVal + 30));
        ShowSymbol(InterSymbolsTable.SymbolFromNameCreating(AT, T("after30")));
        ShowSymbol(InterSymbolsTable.SymbolFromId(AT, InterSymbolsTable.SymbolBaseVal + 1000));
        ShowSymbol(InterSymbolsTable.SymbolFromId(AT, 5));
        ShowSymbol(InterSymbolsTable.SymbolFromId(null, InterSymbolsTable.SymbolBaseVal));
        P("table size %d next %08x\n", AT.SymbolArraySize, AT.NextFreeSymbolId);
        P("in table:");
        foreach (var S in InterSymbolsTable.Symbols(AT)) P(" %S", InterSymbol.Identifier(S));
        P("\n");

        var CT = InterPackage.Scope(cP)!;
        var lab = InterSymbolsTable.SymbolFromNameCreating(CT, T(".lab"));
        InterSymbol.MakeLabel(lab);
        ShowSymbol(lab);
        var loc = InterSymbolsTable.SymbolFromNameCreating(CT, T("loc"));
        InterSymbol.MakeLocal(loc);
        ShowSymbol(loc);
        ShowSymbol(InterSymbolsTable.SymbolFromNameCreating(CT, T("^meta")));
        var pl = InterSymbolsTable.SymbolFromNameCreating(CT, T("pl"));
        InterSymbol.MakePlug(pl);
        ShowSymbol(pl);
        P("plug: defined elsewhere %d connector %d\n", InterSymbol.DefinedElsewhere(pl), InterSymbol.IsConnector(pl));
        InterSymbol.MakeSocket(pl);
        ShowSymbol(pl);
        InterSymbol.MakeMiscellaneous(pl);
        InterSymbol.SetFlag(pl, InterSymbol.SpeculativeIsymf);
        InterSymbol.SetFlag(pl, InterSymbol.MakeNameUniqueIsymf);
        ShowSymbol(pl);
        P("persistent %d\n", InterSymbol.GetPersistentFlags(pl));
        InterSymbol.ClearTransientFlags(pl);
        ShowSymbol(pl);
        InterSymbol.SetPersistentFlags(pl, 0xff);
        ShowSymbol(pl);
        InterSymbol.ClearFlag(pl, InterSymbol.PermitNameClashIsymf);
        ShowSymbol(pl);
        P("misc but undefined %d\n", InterSymbol.MiscButUndefined(InterSymbolsTable.SymbolFromName(AT, T("s1"))));
        ShowSymbol(InterSymbolsTable.SymbolFromName(InterPackage.Scope(mainP), T("a")));
        P("defined inside: %d %d %d\n", InterSymbol.DefinedInside(lab, aP), InterSymbol.DefinedInside(lab, bP),
            InterSymbol.DefinedInside(lab, mainP));
        ShowSymbol(InterPackage.FindSymbolSlowly(mainP, T("loc")));
        ShowSymbol(InterPackage.FindSymbolSlowly(mainP, T("zzz")));
        P("name of a: %S\n", InterPackage.Name(aP));
        f.Log("tables $4 $4 $4\n", AT, CT, null);
    }

    private void WiringTests()
    {
        Section("wiring");
        var AT = InterPackage.Scope(aP)!;
        var BT = InterPackage.Scope(bP)!;
        var s1 = InterSymbolsTable.SymbolFromName(AT, T("s1"))!;
        var s2 = InterSymbolsTable.SymbolFromName(AT, T("s2"))!;
        var x = InterSymbolsTable.SymbolFromNameCreating(BT, T("x"));
        var y = InterSymbolsTable.SymbolFromNameCreating(BT, T("y"));
        f.DebuggingLog.SetAspect(m.InterSymbolsDA, true);
        Wiring.WireTo(x, s1);
        Wiring.WireTo(y, x);
        f.DebuggingLog.SetAspect(m.InterSymbolsDA, false);
        P("x wired %d to %S; y end %S; incoming s1 %d x %d y %d\n", Wiring.IsWired(x),
            InterSymbol.Identifier(Wiring.WiredTo(x)), InterSymbol.Identifier(Wiring.CableEnd(y)),
            s1.WiringInfo.IncomingWireCount, x.WiringInfo.IncomingWireCount, y.WiringInfo.IncomingWireCount);
        P("no incoming: %d %d\n", Wiring.HasNoIncomingConnections(s1), Wiring.HasNoIncomingConnections(y));
        P("lookup y following: %S, not following: %S\n",
            InterSymbol.Identifier(InterSymbolsTable.SymbolFromName(BT, T("y"))),
            InterSymbol.Identifier(InterSymbolsTable.SymbolFromNameNotFollowing(BT, T("y"))));
        Wiring.ShortenWiring(y);
        P("shortened y -> %S; incoming s1 %d x %d\n", InterSymbol.Identifier(Wiring.WiredTo(y)),
            s1.WiringInfo.IncomingWireCount, x.WiringInfo.IncomingWireCount);
        P("ID of s2 from b: %08x\n", InterSymbolsTable.IdFromSymbolInTable(BT, s2));
        P("again: %08x\n", InterSymbolsTable.IdFromSymbolInTable(BT, s2));
        P("ID of x from b: %08x\n", InterSymbolsTable.IdFromSymbolInTable(BT, x));
        P("ID of s1 via package: %08x\n", InterSymbolsTable.IdFromSymbol(I, bP, s1));
        P("ID of s1 via a: %08x\n", InterSymbolsTable.IdFromSymbol(I, aP, s1));
        P("global ID of _plain: %08x\n", InterSymbolsTable.IdFromGlobalSymbol(I, ptypePlain));
        Wiring.WireToName(y, T("/main/a/s5"));
        P("y wired %d to name %d '%S'\n", Wiring.IsWired(y), Wiring.IsWiredToName(y), Wiring.WiredToName(y));
        Wiring.WireTo(y, s2);
        P("y wired to name %d\n", Wiring.IsWiredToName(y));
        foreach (var url in new[] { "/main/a/s2", "/main/a/nosuch", "_plain", "/main/b/x", "/zz/q", "/main/a/" })
        {
            var S = InterSymbolsTable.UrlToSymbol(I, T(url));
            P("URL %s -> ", url);
            ShowSymbol(S);
        }
        for (var i = 0; i < 3; i++)
        {
            var S = InterSymbolsTable.WireToUrl(I, T("/main/a/far"), BT);
            P("wire to URL -> ");
            ShowSymbol(S);
            P("   wired to name '%S'\n", Wiring.WiredToName(S));
        }
        P("wire to existing URL -> ");
        ShowSymbol(InterSymbolsTable.WireToUrl(I, T("/main/a/s6"), BT));
        P("wire to URL ending in slash -> ");
        ShowSymbol(InterSymbolsTable.WireToUrl(I, T("/main/a/"), BT));
        P("write symbols: [");
        TextualInter.WriteSymbol(o, x);
        P("] [");
        TextualInter.WriteSymbol(o, s1);
        P("] [");
        TextualInter.WriteSymbol(o, null);
        P("] [");
        TextualInter.WriteSymbol(o, ptypePlain);
        P("]\n");

        Section("sockets and plugs");
        f.DebuggingLog.SetAspect(m.InterConnectorsDA, true);
        var sock = Wiring.Socket(I, T("sock"), s1);
        ShowSymbol(sock);
        ShowSymbol(Wiring.Socket(I, T("sock"), s1));
        ShowSymbol(Wiring.SocketOnePerNameOnly(I, T("sock"), s2));
        ShowSymbol(Wiring.Socket(I, T("sock2"), s2));
        ShowSymbol(Wiring.FindSocket(I, T("sock")));
        ShowSymbol(Wiring.FindSocket(I, T("nosock")));
        var p1 = Wiring.Plug(I, T("sock"));
        var p2 = Wiring.Plug(I, T("implied`sock2"));
        var p3 = Wiring.Plug(I, T("main`sock"));
        var p4 = Wiring.Plug(I, T("nothing"));
        var p5 = Wiring.Plug(I, T("ns`sock"));
        ShowSymbol(Wiring.Plug(I, T("sock")));
        P("loose: %d %d %d %d %d, seeking '%S'\n", Wiring.IsLoosePlug(p1), Wiring.IsLoosePlug(p2),
            Wiring.IsLoosePlug(p3), Wiring.IsLoosePlug(p4), Wiring.IsLoosePlug(p5), Wiring.NameSoughtByLoosePlug(p2));
        Wiring.ConnectPlugsToSockets(I);
        P("loose: %d %d %d %d %d\n", Wiring.IsLoosePlug(p1), Wiring.IsLoosePlug(p2),
            Wiring.IsLoosePlug(p3), Wiring.IsLoosePlug(p4), Wiring.IsLoosePlug(p5));
        Wiring.LogConnectors(I);
        f.DebuggingLog.SetAspect(m.InterConnectorsDA, false);
        f.Log("symbols $3 $3 $3 $3\n", sock, p1, s1, null);
    }

    // ------------------------------------------------------------------------

    private void AnnotationTests()
    {
        Section("annotations");
        var AT = InterPackage.Scope(aP)!;
        var s1 = InterSymbolsTable.SymbolFromName(AT, T("s1"))!;
        var s5 = InterSymbolsTable.SymbolFromName(AT, T("s5"))!;
        P("translate before: %S trans %S\n", InterSymbol.GetTranslate(s1), InterSymbol.Trans(s1));
        InterSymbol.SetTranslate(s1, T("Trans1"));
        P("translate after: %S trans %S\n", InterSymbol.GetTranslate(s1), InterSymbol.Trans(s1));
        InterSymbol.SetTranslate(s1, T("Trans2"));
        InterSymbol.SetReplacement(s1, T("Old"));
        InterSymbol.SetNamespace(s1, T("NS"));
        P("translate %S replacement %S namespace %S\n", InterSymbol.GetTranslate(s1),
            InterSymbol.GetReplacement(s1), InterSymbol.GetNamespace(s1));
        SymbolAnnotation.SetB(s1, SymbolAnnotation.AssimilatedIann, 1);
        SymbolAnnotation.SetB(s1, SymbolAnnotation.KeepingIann, 1);
        SymbolAnnotation.SetB(s1, SymbolAnnotation.KeepingIann, 0);
        SymbolAnnotation.SetI(s1, SymbolAnnotation.CArrayAddressIann, 12);
        SymbolAnnotation.SetI(s1, SymbolAnnotation.CArrayAddressIann, 0xfffffff0);
        P("b %d %d %d i %d %d\n", SymbolAnnotation.GetB(s1, SymbolAnnotation.AssimilatedIann),
            SymbolAnnotation.GetB(s1, SymbolAnnotation.KeepingIann), SymbolAnnotation.GetB(s5, SymbolAnnotation.AssimilatedIann),
            SymbolAnnotation.GetI(s1, SymbolAnnotation.CArrayAddressIann), SymbolAnnotation.GetI(s5, SymbolAnnotation.CArrayAddressIann));
        P("nonempty %d %d\n", SymbolAnnotation.Nonempty(s1.Annotations), SymbolAnnotation.Nonempty(s5.Annotations));
        P("write [");
        SymbolAnnotation.WriteAnnotations(o, aP.PackageHead, s1);
        P("]\n");
        f.Log("log $3\n", s1);
        var meta = InterSymbolsTable.SymbolFromName(InterPackage.Scope(cP), T("^meta"))!;
        InterSymbol.SetTranslate(meta, T("Never"));
        P("meta translate %S\n", InterSymbol.GetTranslate(meta));
        var set = SymbolAnnotation.NewAnnotationSet();
        string[] texts = ["__translation=\"abc\"", "__assimilated", "__array_address=12",
            "__array_address=-3", "__bogus", "__translation=5", "__assimilated=\"x\"",
            "__my=\"a\\tb\"", "__append=\"bad\\q\"", "__object"];
        foreach (var text in texts)
        {
            var eloc = InterErrors.FileLocation(T(text), null);
            var IA = SymbolAnnotation.ReadAnnotation(I, T(text), eloc, out var E);
            P("read %s: ", text);
            if (E is not null) InterErrors.IssueTo(m, o, E);
            P("invalid %d", SymbolAnnotation.IsInvalid(IA));
            if (!SymbolAnnotation.IsInvalid(IA))
            {
                SymbolAnnotation.ToPair(IA, out var c1, out var c2);
                P(" pair %d %d", c1,
                    c1 is SymbolAnnotation.TranslationIann or SymbolAnnotation.NamespaceIann or SymbolAnnotation.AppendIann ? 0 : c2);
                if (E is null) SymbolAnnotation.WriteToSet(m, IA.Annot!.Iatype, set, IA);
            }
            P("\n");
        }
        P("set [");
        SymbolAnnotation.WriteSet(o, set, aP.PackageHead);
        P("]\n");
        SymbolAnnotation.CopySetToSymbol(set, s5);
        P("copied [");
        SymbolAnnotation.WriteAnnotations(o, aP.PackageHead, s5);
        P("]\n");
        var bad = SymbolAnnotation.FromPair(m, 50, 1);
        P("from pair 50: invalid %d; from pair 99: invalid %d\n", SymbolAnnotation.IsInvalid(bad),
            SymbolAnnotation.IsInvalid(SymbolAnnotation.FromPair(m, 99, 0)));
        var d1 = SymbolAnnotation.Declare(m, 30, T("__thirty"), SymbolAnnotation.TextualIatype);
        var d2 = SymbolAnnotation.Declare(m, 30, T("__thirty"), SymbolAnnotation.IntegerIatype);
        var d3 = SymbolAnnotation.Declare(m, 30, T("__other"), SymbolAnnotation.TextualIatype);
        P("declare 30: %d, again %d, clash %d\n", d1, d2, d3);
        SymbolAnnotation.ShowAnnotations(m, o);
    }

    // ------------------------------------------------------------------------

    private void PairTests()
    {
        Section("I6 numbers");
        string[] nums = ["0", "123", "-123", "$FF", "$$101", "2147483647", "2147483648",
            "-2147483648", "-2147483649", "$FFFFFFFF", "$100000000", "12a", "$G", "", "-", "$$2",
            "0123456789012345678901234567890123456789"];
        foreach (var num in nums)
        {
            var p = InterValuePairs.NumberFromI6Notation(T(num), out var overflow);
            P("'%s' -> %08x %08x overflow %d number %d base %d one %d zero %d\n", num, p.DataFormat,
                p.DataContent, overflow, InterValuePairs.IsNumber(p), InterValuePairs.ToBase(p),
                InterValuePairs.IsOne(p), InterValuePairs.IsZero(p));
        }

        Section("pairs");
        var IBM = InterBookmark.AtEndOfThisPackage(aP);
        dummyInA = Inode.NewWith2DataFields(IBM, InterInstruction.NopIst, 0, 0, null, 2);
        string[] vals = ["12", "-5", "0x1F", "0b101", "0x1G", "0b2", "1z", "\"hello\\n\"", "\"bad\\q\"",
            "\"x\"y\"", "r\"1.5\"", "r\"$1.5e3\"", "dw\"word\"", "dwp\"words\"", "glob\"stuff\"", "!undef", "s2", "brandnew",
            "brandnew", "/main/a/s6", "/main/b/x", "##thing", "?", "\"", "-", "99999999999", "128", "-129", "2", "65535", "0xFF",
            "0x100", "0x1FFFFFFFF", "1234567890123456789012345678901234567"];
        InterType[] types = [InterTypes.Unchecked(), InterTypes.FromConstructorCode(InterTypes.Int8Itconc),
            InterTypes.FromConstructorCode(InterTypes.Int2Itconc), InterTypes.FromConstructorCode(InterTypes.Int16Itconc)];
        for (var t = 0; t < 4; t++)
        {
            for (var i = 0; i < 34; i++)
            {
                if (t > 0 && i >= 10 && i < 22) continue;
                var eloc = InterErrors.FileLocation(T(vals[i]), null);
                var E = TextualInter.ParsePair(T(vals[i]), eloc, IBM, types[t], T(vals[i]), out var p);
                P("%d '%s': ", t, vals[i]);
                if (E is not null) InterErrors.IssueTo(m, o, E);
                else
                {
                    TextualInter.WritePair(o, dummyInA, p);
                    P(" (%08x)", p.DataFormat);
                    if (InterValuePairs.IsSymbolic(p))
                    {
                        var S = InterValuePairs.ToSymbolAt(p, dummyInA);
                        P(" -> %S speculative %d", InterSymbol.Identifier(S), InterSymbol.GetFlag(S, InterSymbol.SpeculativeIsymf));
                    }
                    P("\n");
                }
            }
        }
        InterPair[] reals = [InterValuePairs.Real(IBM, 1.5), InterValuePairs.Real(IBM, -2.25), InterValuePairs.Real(IBM, 0)];
        foreach (var p in reals)
        {
            P("real: ");
            TextualInter.WritePair(o, dummyInA, p);
            P("\n");
        }
        InterPair[] bases = [InterValuePairs.NumberInBase(255, 16), InterValuePairs.NumberInBase(5, 2), InterValuePairs.SignedNumber(-7)];
        foreach (var p in bases)
        {
            P("base: ");
            TextualInter.WritePair(o, dummyInA, p);
            P("\n");
        }
        var odd = new InterPair { DataFormat = 77, DataContent = 0 };
        P("odd: ");
        TextualInter.WritePair(o, dummyInA, odd);
        P("\n");
        var txt = InterValuePairs.FromText(IBM, T("in a"));
        InterValuePairs.Set(dummyInA, Inode.DataIfld, txt);
        var back = InterValuePairs.Get(dummyInA, Inode.DataIfld);
        P("set/get: %08x %08x words %08x %08x node %F\n", back.DataFormat, back.DataContent,
            InterValuePairs.ToWord1(back), InterValuePairs.ToWord2(back), dummyInA);
        P("text %S real %S dword %S glob %S\n", InterValuePairs.ToText(I, txt),
            InterValuePairs.ToTextualReal(I, txt), InterValuePairs.ToDictionaryWord(I, txt), InterValuePairs.ToGlobText(I, txt));
        var grid = new uint[200];
        for (var i = 0; i < 200; i++) grid[i] = 1000 + (uint)i;
        InterErrorMessage? TE = null;
        var tp = InterValuePairs.Transpose(txt, grid, 200, ref TE);
        var np = InterValuePairs.Transpose(InterValuePairs.Number(5), grid, 200, ref TE);
        P("transposed %08x %08x / %08x %08x\n", tp.DataFormat, tp.DataContent, np.DataFormat, np.DataContent);

        Section("pair verification");
        InterPair[] checks = [InterValuePairs.Number(5), InterValuePairs.Number(300),
            InterValuePairs.SignedNumber(-200), txt, InterValuePairs.Undef(), odd];
        for (var i = 0; i < 6; i++)
        {
            var E = InterValuePairs.Verify(aP, dummyInA, checks[i], types[1]);
            P("verify %d: ", i);
            if (E is not null) InterErrors.IssueTo(m, o, E);
            else P("ok\n");
        }
        var sym = InterValuePairs.Symbolic(IBM, InterSymbolsTable.SymbolFromName(InterPackage.Scope(aP), T("s2")));
        var VE = InterValuePairs.Verify(aP, dummyInA, sym, types[1]);
        P("verify symbolic: ");
        if (VE is not null) InterErrors.IssueTo(m, o, VE);
        else P("ok\n");
        var badSym = new InterPair { DataFormat = InterValuePairs.SymbolicIval, DataContent = InterSymbolsTable.SymbolBaseVal + 999 };
        VE = InterValuePairs.Verify(aP, dummyInA, badSym, types[1]);
        P("verify bad symbolic: ");
        if (VE is not null) InterErrors.IssueTo(m, o, VE);
        else P("ok\n");
    }

    // ------------------------------------------------------------------------

    private void TypeTests()
    {
        Section("type constructors");
        for (uint ID = 0; ID <= 27; ID++)
        {
            var itc = InterTypes.ConstructorFromId(ID);
            P("%d valid %d: ", ID, InterTypes.IsValidConstructorCode(ID));
            if (itc is null)
            {
                P("none\n");
                continue;
            }
            P("'%S' %d..%d enum %d base %d arity %d / ", itc.ConstructorKeyword,
                (int)itc.MinValue, (int)itc.MaxValue, itc.IsEnumerated, itc.IsBase, itc.Arity);
            var type = InterTypes.FromConstructorCode(ID);
            InterTypes.WriteType(o, type);
            P(" / arity %d possible0 %d possible1 %d possible2 %d possible3 %d unchecked %d enum %d\n",
                InterTypes.TypeArity(type),
                InterTypes.ArityIsPossible(type, 0), InterTypes.ArityIsPossible(type, 1),
                InterTypes.ArityIsPossible(type, 2), InterTypes.ArityIsPossible(type, 3),
                InterTypes.IsUnchecked(type), InterTypes.IsEnumerated(type));
        }
        P("from name int16: %d, nosuch: %d, empty: %d\n",
            InterTypes.ConstructorFromName(T("int16"))!.ConstructorId,
            InterTypes.ConstructorFromName(T("nosuch")) is null,
            InterTypes.ConstructorFromName(T(""))!.ConstructorId);

        Section("parsing types");
        var AT = InterPackage.Scope(aP);
        string[] texts = ["int32", "int2", "void", "list of unchecked", "list of int32",
            "rulebook of unchecked", "activity on unchecked", "column of unchecked", "table of unchecked",
            "description of unchecked", "relation of unchecked to unchecked", "relation of int8 to int8",
            "relation of nosuch to int8", "function unchecked unchecked -> unchecked", "function void -> void",
            "rule unchecked -> int32", "struct unchecked unchecked unchecked", "struct int8",
            "unary-cov unchecked", "unary-con unchecked", "binary-cov-cov unchecked and unchecked",
            "binary-con-con int8 and unchecked", "nosuch", "/main/a/", "", "list of"];
        foreach (var text in texts)
        {
            var eloc = InterErrors.FileLocation(T(text), null);
            var type = InterTypes.ParseSimple(AT, eloc, T(text), out var E);
            P("'%s': ", text);
            if (E is not null) InterErrors.IssueTo(m, o, E);
            else
            {
                InterTypes.WriteType(o, type);
                P(" (%d)\n", InterTypes.ConstructorCode(type));
            }
            var isstd = new InterSemisimpleTypeDescription();
            InterTypes.InitialiseIsstd(isstd);
            E = InterTypes.ParseSemisimple(T(text), AT, eloc, isstd);
            P("   semisimple %d arity %d:", isstd.ConstructorCode, isstd.Arity);
            for (var j = 0; j < isstd.Arity; j++) P(" %08x", isstd.OperandTids[j]);
            P(" error %d\n", E is not null);
            InterTypes.DisposeOfIsstd(isstd);
        }
        var big = new InterSemisimpleTypeDescription();
        InterTypes.InitialiseIsstd(big);
        for (var i = 0; i < 70; i++) InterTypes.AddOperandToIsstd(big, AT, InterTypes.FromConstructorCode((uint)(1 + i % 26)));
        // Upstream's array doubles from 32 entries: 70 operands need a capacity of 128.
        P("big arity %d capacity %d last %d\n", big.Arity, 128, big.OperandTids[69]);
        InterTypes.DisposeOfIsstd(big);

        Section("type conformance");
        uint[] codes = [InterTypes.UncheckedItconc, InterTypes.Int32Itconc, InterTypes.Int16Itconc, InterTypes.Int8Itconc,
            InterTypes.Int2Itconc, InterTypes.RealItconc, InterTypes.TextItconc, InterTypes.EnumItconc, InterTypes.ListItconc,
            InterTypes.FunctionItconc, InterTypes.StructItconc, InterTypes.VoidItconc];
        foreach (var ci in codes)
            foreach (var cj in codes)
            {
                var E = InterTypes.CanBeUsedAs(InterTypes.FromConstructorCode(ci), InterTypes.FromConstructorCode(cj), T("v"), null);
                if (E is not null) P("%d as %d: %S\n", ci, cj, E.ErrorBody);
                else P("%d as %d: ok\n", ci, cj);
            }
        long[] Ns = [-2147483649L, -2147483648L, -129, -128, -1, 0, 1, 2, 127, 128, 32767, 32768,
            65535, 65536, 2147483647L, 2147483648L, 4294967295L, 4294967296L];
        for (var i = 0; i < Ns.Length; i++)
        {
            P("%d:", i);
            foreach (var c in codes)
            {
                var type = InterTypes.FromConstructorCode(c);
                P(" %d%d", InterTypes.LiteralIsInRange(Ns[i], type), InterTypes.UnsignedLiteralIsInRange(Ns[i], type));
            }
            P("\n");
        }
        var unk = InterTypes.Unchecked();
        unk.UnderlyingConstructor = 99;
        P("bad constructor: %d ", InterTypes.ConstructorCode(unk));
        InterTypes.WriteType(o, unk);
        P("\n");
        var tid1 = InterTypes.FromTid(AT, 0);
        var tid2 = InterTypes.FromTid(AT, InterTypes.ListItconc);
        var tid3 = InterTypes.FromTid(AT, 5000);
        P("from TID: %d %d %d; to TID: %d\n", InterTypes.ConstructorCode(tid1), InterTypes.ConstructorCode(tid2),
            InterTypes.ConstructorCode(tid3), InterTypes.ToTid(AT, tid2));
        var s1 = InterSymbolsTable.SymbolFromName(AT, T("s1"))!;
        P("of symbol s1: %d; expresses value %d\n", InterTypes.ConstructorCode(InterTypes.OfSymbol(s1)),
            InterTypes.ExpressesValue(s1));
        var aname = InterSymbolsTable.SymbolFromName(InterPackage.Scope(mainP), T("a"))!;
        P("of symbol a: %d; expresses value %d\n", InterTypes.ConstructorCode(InterTypes.OfSymbol(aname)),
            InterTypes.ExpressesValue(aname));
    }

    // ------------------------------------------------------------------------

    private void DumpTree(InterTreeNode node, int depth)
    {
        for (var i = 0; i < depth; i++) P("  ");
        P("%F L%d\n", node, Inode.GetLevel(node));
        foreach (var C in InterTree.Children(node))
        {
            if (InterTree.Parent(C) != node) P("BAD PARENT\n");
            DumpTree(C, depth + 1);
        }
    }

    private static InterTreeNode Nop(InterBookmark IBM, uint level, uint tag) =>
        Inode.NewWith1DataField(IBM, InterInstruction.NopIst, tag, null, level);

    private void CountVisitor(InterTree tree, InterTreeNode node, object? state)
    {
        ((int[])state!)[0]++;
        P(" %d", node.W.Instruction[Inode.DataIfld]);
    }

    private void PlacementTests()
    {
        Section("node placement");
        var IBM = InterBookmark.AtEndOfThisPackage(bP);
        f.Log("bookmark $5\n", IBM);
        var n1 = Nop(IBM, 2, 1);
        NodePlacement.MoveToMovingBookmark(n1, IBM);
        f.Log("bookmark $5\n", IBM);
        var n2 = Nop(IBM, 2, 2);
        NodePlacement.MoveToMovingBookmark(n2, IBM);
        var n3 = Nop(IBM, 3, 3);
        NodePlacement.MoveToMovingBookmark(n3, IBM);
        var n4 = Nop(IBM, 4, 4);
        NodePlacement.MoveToMovingBookmark(n4, IBM);
        var n5 = Nop(IBM, 2, 5);
        NodePlacement.MoveToMovingBookmark(n5, IBM);
        f.Log("bookmark $5\n", IBM);
        var before = InterBookmark.New(n2, NodePlacement.BeforeNodeplacement);
        var n6 = Nop(before, 2, 6);
        NodePlacement.MoveToMovingBookmark(n6, before);
        f.Log("before $5\n", before);
        var first = InterBookmark.FirstChildOf(n2);
        var n7 = Nop(first, 3, 7);
        NodePlacement.MoveToMovingBookmark(n7, first);
        var imm = InterBookmark.ImmediatelyAfter(n2);
        var n8 = Nop(imm, 3, 8);
        NodePlacement.MoveToMovingBookmark(n8, imm);
        var after4 = InterBookmark.AfterThisNode(n4);
        var n9 = Nop(after4, 2, 9);
        NodePlacement.MoveToMovingBookmark(n9, after4);
        var last = InterBookmark.LastChildOf(n5);
        var n10 = Nop(last, 3, 10);
        NodePlacement.MoveToMovingBookmark(n10, last);
        var shifted = InterBookmark.Shifted(last, NodePlacement.AsFirstChildOfNodeplacement);
        f.Log("shifted $5 package $6 baseline %d\n", shifted, InterBookmark.Package(shifted), InterBookmark.Baseline(shifted));
        DumpTree(bP.PackageHead, 0);
        P("children of n2: 2nd %F 3rd %F\n", InterTree.SecondChild(n2), InterTree.ThirdChild(n2));
        NodePlacement.MoveTo(n7, InterBookmark.AfterThisNode(n10));
        NodePlacement.Remove(n3);
        P("removed n3: parent %d\n", InterTree.Parent(n3) is null);
        NodePlacement.MoveTo(n3, InterBookmark.FirstChildOf(n9));
        NodePlacement.SetLevels(n9, 6);
        DumpTree(bP.PackageHead, 0);
        var rootbm = InterBookmark.AtStartOfThisRepository(I);
        var n11 = Nop(rootbm, 0, 11);
        NodePlacement.MoveToMovingBookmark(n11, rootbm);
        P("root first child %F\n", InterTree.FirstChild(I.RootNode));
        var inpack = InterBookmark.AtStartOfThisRepository(I);
        InterBookmark.MoveIntoPackage(inpack, aP);
        f.Log("moved into a: $5 package $6 scope $4\n", inpack, InterBookmark.Package(inpack), InterBookmark.Scope(inpack));
        InterBookmark.MoveIntoPackage(inpack, I.RootPackage);
        f.Log("moved into root: $5 package $6 scope $4\n", inpack, InterBookmark.Package(inpack), InterBookmark.Scope(inpack));

        var seven = InterBookmark.AtEndOfThisPackage(bP);
        var p7 = Nop(seven, 2, 70);
        NodePlacement.MoveToMovingBookmark(p7, seven);
        var inside7 = InterBookmark.FirstChildOf(p7);
        for (uint i = 1; i <= 8; i++)
        {
            var k = Nop(inside7, 3, 70 + i);
            NodePlacement.MoveToMovingBookmark(k, inside7);
        }
        P("nth: %F %F %F %F %F %F %F\n", InterTree.FirstChild(p7), InterTree.SecondChild(p7),
            InterTree.ThirdChild(p7), InterTree.FourthChild(p7), InterTree.FifthChild(p7),
            InterTree.SixthChild(p7), InterTree.SeventhChild(p7));
        P("last %F parent of last %F prev %F next %F\n", InterTree.LastChild(p7),
            InterTree.Parent(InterTree.LastChild(p7)), InterTree.Previous(InterTree.LastChild(p7)),
            InterTree.Next(InterTree.LastChild(p7)));

        var count = new int[1];
        P("traverse:");
        InterTree.Traverse(I, CountVisitor, count, null, (int)InterInstruction.NopIst);
        P(" (%d)\ntraverse b only:", count[0]);
        count[0] = 0;
        InterTree.Traverse(I, CountVisitor, count, bP, -(int)InterInstruction.PackageIst);
        P(" (%d)\ntraverse root:", count[0]);
        count[0] = 0;
        InterTree.TraverseRootOnly(I, CountVisitor, count, (int)InterInstruction.NopIst);
        P(" (%d)\n", count[0]);

        Section("extending");
        var ext = InterBookmark.AtEndOfThisPackage(cP);
        var e1 = Nop(ext, 2, 100);
        P("e1 %F\n", e1);
        Inode.ExtendInstructionBy(e1, 3);
        e1.W.Instruction[Inode.DataIfld + 3] = 0xabc;
        P("e1 %F\n", e1);
        f.DebuggingLog.SetAspect(m.InterMemoryDA, true);
        InterTreeNode lastNode = null!;
        for (var i = 0; i < 1200; i++) lastNode = Nop(ext, 2, 200 + (uint)i);
        P("last %F\n", lastNode);
        Inode.ExtendInstructionBy(lastNode, 5000);
        P("extended %d at %d\n", lastNode.W.Extent, lastNode.W.Index);
        var afterNode = Nop(ext, 2, 9999);
        P("after %F\n", afterNode);
        Inode.ExtendInstructionBy(afterNode, 10000);
        P("moved: extent %d at %d in room %d: %08x %08x %08x ... %08x preframe %08x\n", afterNode.W.Extent,
            afterNode.W.Index, afterNode.W.InRoom.AllocationId, afterNode.W.Instruction[0], afterNode.W.Instruction[1],
            afterNode.W.Instruction[2], afterNode.W.Instruction[10002], Inode.GetPreframe(afterNode, Inode.PreframeSkipAmount));
        var later = Nop(ext, 2, 8888);
        P("later %F in room %d\n", later, later.W.InRoom.AllocationId);
        f.DebuggingLog.SetAspect(m.InterMemoryDA, false);
        P("is %d isnt %d id %d; null: is %d isnt %d id %d level %d\n", Inode.Is(e1, InterInstruction.NopIst),
            Inode.Isnt(e1, InterInstruction.NopIst), Inode.GetConstructId(e1), Inode.Is(null, InterInstruction.NopIst),
            Inode.Isnt(null, InterInstruction.NopIst), Inode.GetConstructId(null), Inode.GetLevel(null));
        P("vflag %d", Inode.GetVflag(e1));
        Inode.SetVflag(e1);
        P(" %d preframe %08x\n", Inode.GetVflag(e1), Inode.GetPreframe(e1, Inode.PreframeOriginAndVflag));
    }

    // ------------------------------------------------------------------------

    private void ErrorTests()
    {
        Section("errors");
        var tfp = TextFiles.At(Filenames.FromText(T("somewhere/file.intert")), 17);
        var eloc = InterErrors.FileLocation(T("the line"), tfp);
        InterErrors.IssueTo(m, o, InterErrors.Plain(T("plain error"), eloc));
        InterErrors.IssueTo(m, o, InterErrors.Quoted(T("quoted error"), T("the quote"), eloc));
        InterErrors.IssueTo(m, o, InterErrors.Plain(T("no location"), null));
        var beloc = InterErrors.InterbLocation(Filenames.FromText(T("kit/arch.interb")), 0x1234);
        InterErrors.IssueTo(m, o, InterErrors.Quoted(T("binary error"), T("q"), beloc));
        InterErrors.Issue(m, InterErrors.Plain(T("issued"), eloc));
        var nowhere = InterErrors.FileLocation(null, null);
        InterErrors.IssueTo(m, o, InterErrors.Plain(T("nowhere"), nowhere));

        var IBM = InterBookmark.AtEndOfThisPackage(cP);
        var n = Nop(IBM, 2, 1);
        P("no eloc: %d\n", Inode.GetErrorLocation(n) is null);
        Inode.AttachErrorLocation(n, eloc);
        P("preframe %08x blame %f\n", Inode.GetPreframe(n, Inode.PreframeOriginAndVflag), I.BlameErrorsOnThisFile);
        InterErrors.IssueTo(m, o, Inode.Error(n, T("node error"), T("nq")));
        Inode.SetVflag(n);
        Inode.AttachErrorLocation(n, beloc);
        P("preframe %08x vflag %d blame %f\n", Inode.GetPreframe(n, Inode.PreframeOriginAndVflag),
            Inode.GetVflag(n), I.BlameErrorsOnThisFile);
        InterErrors.IssueTo(m, o, Inode.Error(n, T("node error 2"), null));
        var big = InterErrors.InterbLocation(Filenames.FromText(T("big.interb")), 0x7ffffff0);
        Inode.AttachErrorLocation(n, big);
        P("preframe %08x\n", Inode.GetPreframe(n, Inode.PreframeOriginAndVflag));
        InterErrors.IssueTo(m, o, Inode.Error(n, T("node error 3"), null));
        InterErrors.IssueTo(m, o, Inode.Error(null, T("null node"), null));

        Section("text");
        P("[");
        TextualInter.WriteText(o, Str.NewFromWideString("a\tb\nc\"d\\eé"));
        P("]\n");
        string[] lits = ["\"plain\"", "\"esc\\t\\n\\\\\\\"\"", "\"bad\\x\"", "\"tab\there\"", "\"ctl\u0001\""];
        for (var i = 0; i < lits.Length; i++)
        {
            var parsed = Str.New();
            var S = T(lits[i]);
            var E = TextualInter.ParseLiteralText(parsed, S, 1, Str.Len(S) - 2, null);
            P("parse %d: [%S] ", i, parsed);
            if (E is not null) InterErrors.IssueTo(m, o, E);
            else P("ok\n");
        }
        P("acceptable: %d %d %d %d\n", TextualInter.CharAcceptable(9), TextualInter.CharAcceptable(10),
            TextualInter.CharAcceptable(13), TextualInter.CharAcceptable(0x20));

        Section("finding symbols");
        var AT = InterPackage.Scope(aP);
        var MT = InterPackage.Scope(mainP);
        foreach (var name in new[] { "/main/a/s2", "/main/a/", "/main/zz/q", "nosuch", "s1", "/main/a/s6" })
        {
            var S = TextualInter.FindSymbolInTable(AT, null, T(name), 0, out var E);
            P("find %s: ", name);
            if (E is not null) InterErrors.IssueTo(m, o, E);
            else ShowSymbol(S);
        }
        void Report(string what, InterSymbol? S, InterErrorMessage? E)
        {
            P(what);
            if (E is not null) InterErrors.IssueTo(m, o, E);
            else ShowSymbol(S);
        }
        var sym = TextualInter.FindSymbolInTable(MT, null, T("a"), InterInstruction.VariableIst, out var FE);
        Report("find a as variable: ", sym, FE);
        sym = TextualInter.FindSymbolInTable(MT, null, T("a"), InterInstruction.PackageIst, out FE);
        Report("find a as package: ", sym, FE);
        sym = TextualInter.FindSymbolInTable(AT, null, T("s1"), InterInstruction.VariableIst, out FE);
        Report("find s1 as variable: ", sym, FE);
        var IBM2 = InterBookmark.AtEndOfThisPackage(aP);
        sym = TextualInter.FindGlobalSymbol(IBM2, null, T("_plain"), InterInstruction.PackagetypeIst, out FE);
        Report("find global _plain: ", sym, FE);
        sym = TextualInter.FindGlobalSymbol(IBM2, null, T("s1"), 0, out FE);
        Report("find global s1: ", sym, FE);
        sym = TextualInter.FindSymbol(IBM2, null, T("s2"), 0, out FE);
        Report("find at bookmark s2: ", sym, FE);
        sym = TextualInter.NewSymbol(null, AT, T("s2"), out FE);
        Report("new s2: ", sym, FE);
        sym = TextualInter.NewSymbol(null, MT, T("a"), out FE);
        Report("new a: ", sym, FE);
        sym = TextualInter.NewSymbol(null, AT, T("newer"), out FE);
        Report("new newer: ", sym, FE);

        Section("transmigration cache");
        var s1 = InterSymbolsTable.SymbolFromName(AT, T("s1"))!;
        var s2 = InterSymbolsTable.SymbolFromName(AT, T("s2"))!;
        P("known %d\n", Transmigration.KnownEquivalent(s1) is null);
        Transmigration.LearnEquivalent(s1, s2);
        P("known %S\n", InterSymbol.Identifier(Transmigration.KnownEquivalent(s1)));
        Transmigration.BeginCacheSession(m);
        P("known %d\n", Transmigration.KnownEquivalent(s1) is null);

        Section("metadata and provenance");
        P("keys: %d %d %d\n", Metadata.ValidKey(T("^key")), Metadata.ValidKey(T("key")), Metadata.ValidKey(T("")));
        P("exists: %d\n", Metadata.Exists(cP, T("^meta")));
        var p0 = Provenance.Nowhere();
        var p1 = Provenance.AtFileAndLine(T("src/File.i6t"), 12);
        Provenance.AdvanceLine(ref p1, 3);
        Provenance.AdvanceLine(ref p0, 3);
        P("p0 [");
        Provenance.Write(f, o, p0);
        P("] %d %d p1 [", Provenance.IsSomewhere(p0), Provenance.GetLine(p0));
        Provenance.Write(f, o, p1);
        P("] %d %d %f\n", Provenance.IsSomewhere(p1), Provenance.GetLine(p1), Provenance.GetFilename(p1));
        Provenance.SetLine(ref p1, 99);
        P("set %d\n", Provenance.GetLine(p1));
    }

    // ------------------------------------------------------------------------

    [Fact]
    public void BinaryRoundTripMatchesOracleTranscript()
    {
        BinaryTests();
        Compare("bytecode-binary-oracle.txt");
    }

    [Fact]
    public void TruncatedBinaryFileMatchesOracleTranscript()
    {
        BinaryTests();
        Str.Clear(o);
        Section("truncated");
        var F = ScratchFile("tree.interb");
        var G = ScratchFile("truncated.interb");
        var bytes = File.ReadAllBytes(Filenames.ToText(F).ToString());
        File.WriteAllBytes(Filenames.ToText(G).ToString(), bytes[..60]);
        var K = InterTree.New(m);
        var e = Assert.Throws<FatalErrorException>(() => BinaryInter.Read(K, G));
        Assert.Equal(1, e.ExitCode);
        Compare("bytecode-truncated-oracle.txt");
    }

    private void DumpFile(Filename F)
    {
        var fh = BinaryFiles.OpenForReading(f, F);
        int c, n = 0;
        while ((c = fh.Getc()) >= 0)
        {
            P("%02x", c);
            if (++n % 32 == 0) P("\n");
            else P(" ");
        }
        P("\n(%d bytes)\n", n);
        BinaryFiles.Close(fh);
    }

    private void DumpTable(InterSymbolsTable? T)
    {
        f.Log("table $4:\n", T);
        foreach (var S in InterSymbolsTable.Symbols(T))
        {
            f.Log("  $3 type %d flags %d wired %d", S, InterSymbol.GetType(S), InterSymbol.GetPersistentFlags(S), Wiring.IsWired(S));
            if (Wiring.IsWired(S)) f.Log(" to $3", Wiring.WiredTo(S));
            if (Wiring.IsWiredToName(S)) f.Log(" to name %S", Wiring.WiredToName(S));
            if (InterSymbol.Definition(S) is { } D) f.Log(" defined %F", D);
            P(" [");
            SymbolAnnotation.WriteAnnotations(o, InterTree.FirstChild(I.RootNode)!, S);
            P("]\n");
        }
    }

    private void BinaryTests()
    {
        Section("binary write");
        I = InterTree.New(m);
        var globals = InterTree.GlobalScope(I);
        ptypePlain = InterSymbolsTable.SymbolFromNameCreating(globals, T("_plain"));
        ptypeCode = InterSymbolsTable.SymbolFromNameCreating(globals, T("_code"));
        mainP = MakePackage(null, "main", ptypePlain, false)!;
        aP = MakePackage(mainP, "a", ptypePlain, false)!;
        bP = MakePackage(mainP, "b", ptypePlain, false)!;
        cP = MakePackage(aP, "c", ptypeCode, false)!;
        var AT = InterPackage.Scope(aP);
        var BT = InterPackage.Scope(bP);
        var s1 = InterSymbolsTable.SymbolFromNameCreating(AT, T("s1"));
        InterSymbol.SetTranslate(s1, T("Translated"));
        SymbolAnnotation.SetB(s1, SymbolAnnotation.AssimilatedIann, 1);
        SymbolAnnotation.SetB(s1, SymbolAnnotation.ObjectIann, 1);
        SymbolAnnotation.SetI(s1, SymbolAnnotation.I6GlobalOffsetIann, 77);
        var s2 = InterSymbolsTable.SymbolFromNameCreating(AT, T("s2"));
        InterSymbol.SetFlag(s2, InterSymbol.MakeNameUniqueIsymf);
        InterSymbol.SetFlag(s2, InterSymbol.SpeculativeIsymf);
        var x = InterSymbolsTable.SymbolFromNameCreating(BT, T("x"));
        var y = InterSymbolsTable.SymbolFromNameCreating(BT, T("y"));
        Wiring.WireTo(x, s1);
        Wiring.WireTo(y, x);
        var lab = InterSymbolsTable.SymbolFromNameCreating(InterPackage.Scope(cP), T(".here"));
        InterSymbol.MakeLabel(lab);
        InterPackage.SetFlag(aP, InterPackage.UsedPackageFlag);
        InterPackage.SetFlag(bP, InterPackage.MarkPackageFlag);
        InterPackage.SetPersistentFlags(cP, 0x82);
        TextualInter.Write(o, I, null);
        var F = ScratchFile("tree.interb");
        f.DebuggingLog.SetAspect(m.InterFileReadDA, true);
        BinaryInter.Write(F, I);
        DumpFile(F);

        Section("binary read");
        var K = InterTree.New(m);
        BinaryInter.Read(K, F);
        f.DebuggingLog.SetAspect(m.InterFileReadDA, false);
        TextualInter.Write(o, K, null);
        var J = I;
        I = K;
        foreach (var url in new[] { "/main", "/main/a", "/main/b", "/main/a/c" })
        {
            var pack = InterPackage.FromUrl(K, T(url))!;
            DescribePackage(pack);
            DumpTable(InterPackage.Scope(pack));
        }
        DumpTable(InterTree.GlobalScope(K));
        P("trees %d %d share warehouse %d; next resource %d\n", J.AllocationId, K.AllocationId,
            J.Housed == K.Housed, K.Housed.NextFreeResourceId);
        var G = ScratchFile("tree2.interb");
        BinaryInter.Write(G, K);
        DumpFile(G);
    }

    [Fact]
    public void LoggingAnAnnotatedSymbolBeforeItsPackageIsKnownFailsAsUpstream()
    {
        // Upstream's INTER_BINARY_DA log of a symbol with a translation, read before its
        // table belongs to a package, dereferences a null tree (the reference build
        // segfaults); the port fails at the same point.
        BinaryTests();
        f.DebuggingLog.SetAspect(m.InterBinaryDA, true);
        var K = InterTree.New(m);
        Assert.Throws<NullReferenceException>(() => BinaryInter.Read(K, ScratchFile("tree.interb")));
    }

    // ------------------------------------------------------------------------

    private void Compare(string oracle)
    {
        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(DataDirectory, oracle)));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(o))
            .Replace(scratchDirectory.Replace('\\', '/'), "/tmp/bpscratch");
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
}
