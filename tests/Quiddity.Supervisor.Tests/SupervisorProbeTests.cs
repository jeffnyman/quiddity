using System.Text;
using Quiddity.Arch;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Literate;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Supervisor.Tests;

[CollectionDefinition("Working directory", DisableParallelization = true)]
public sealed class WorkingDirectoryCollection;

/// <summary>
/// The supervisor module's Chapters 1-3, checked against <c>Data/supervisor-probe.c</c>:
/// this repeats every step of the probe, in the same order, and compares what it
/// writes to standard output and standard error with what the probe wrote, recorded
/// in <c>Data/supervisor-probe.txt</c> and <c>Data/supervisor-probe-err.txt</c>. Like
/// the probe, it works in a copy of <c>Data/probe</c>, since it writes the registry's
/// pages there.
/// </summary>
[Collection("Working directory")]
public sealed class SupervisorProbeTests
{
    private FoundationModule f = null!;
    private SupervisorModule s = null!;
    private TextStream OUT = null!;
    private InbuildGenre probeGenre = null!;
    private BuildSkill probeSkill = null!;

    [Fact]
    public void MatchesProbe()
    {
        var scratch = Path.Combine(Path.GetTempPath(), "quiddity-supervisor-tests", Guid.NewGuid().ToString("N"));
        CopyDirectory(Path.Combine(InbuildRunner.DataDirectory, "probe"), scratch);
        var saved = Environment.CurrentDirectory;
        var stdout = Streams.NewInMemory();
        var stderr = Streams.NewInMemory();
        try
        {
            Environment.CurrentDirectory = scratch;
            Run(stdout, stderr);
        }
        finally
        {
            Environment.CurrentDirectory = saved;
        }
        var expected = InbuildRunner.ReadText(Path.Combine(InbuildRunner.DataDirectory, "supervisor-probe.txt"));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(stdout));
        AssertSameLines(expected, actual);
        var expectedErr = InbuildRunner.ReadText(Path.Combine(InbuildRunner.DataDirectory, "supervisor-probe-err.txt"));
        var actualErr = Encoding.UTF8.GetString(Streams.AsUtf8String(stderr));
        AssertSameLines(expectedErr, actualErr);
    }

    private static void AssertSameLines(string expected, string actual)
    {
        var e = expected.Split('\n');
        var a = actual.Split('\n');
        for (var i = 0; i < Math.Min(e.Length, a.Length); i++)
            Assert.True(e[i] == a[i], $"line {i + 1}:\nexpected: {e[i]}\nactual:   {a[i]}");
        Assert.Equal(e.Length, a.Length);
    }

    private static void CopyDirectory(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var file in Directory.GetFiles(from)) File.Copy(file, Path.Combine(to, Path.GetFileName(file)));
        foreach (var dir in Directory.GetDirectories(from)) CopyDirectory(dir, Path.Combine(to, Path.GetFileName(dir)));
    }

    private static TextStream T(string s) => Str.NewFromWideString(s);

    private void Run(TextStream stdout, TextStream stderr)
    {
        f = new FoundationModule(stdout, stderr, InbuildTool.InbuildTool.Identity) { PlatformName = "linux" };
        f.Shell.CommandQuoteCharacter = '\'';
        f.Shell.Executor = command => command.StartsWith("false", StringComparison.Ordinal) ? 256 : 0;
        OUT = f.StdOut;

        var literate = new LiterateModule(f);
        var syntaxNonterminals = new SyntaxNonterminals();
        var htmlNonterminals = new HtmlNonterminals();
        var supervisorNonterminals = new SupervisorNonterminals();
        var words = new WordsModule(f, syntaxNonterminals.Register, htmlNonterminals.Register,
            supervisorNonterminals.Register);
        var syntax = new SyntaxModule(words, syntaxNonterminals, InbuildTool.InbuildTool.SyntaxSetup);
        var html = new HtmlModule(f, words, htmlNonterminals);
        var arch = new ArchModule(f);
        s = new SupervisorModule(f, words, syntax, html, arch, supervisorNonterminals, literate);
        var internalPath = InbuildRunner.Slashed(Path.Combine(InbuildRunner.RepositoryRoot, "upstream", "Internal"));
        Supervisor.AddNest(s, Pathnames.FromText(T(internalPath)), Nests.InternalNestTag);
        Supervisor.OptioneeringComplete(s, null, false, null);
        Supervisor.GoOperational(s);

        probeGenre = Genres.New(s, T("probe"), T("probe-metadata"), true);
        probeGenre.WriteWork = (gen, o, work) => f.WriteTo(o, "%S by %S", work.Title, work.AuthorName);
        probeGenre.ConstructGraph = (gen, C) => f.WriteTo(OUT, "(probe: construct graph of %S)\n", C.Edition.Work.Title);
        probeGenre.BuildingSoon = (InbuildGenre gen, InbuildCopy C, ref BuildVertex V) =>
            f.WriteTo(OUT, "(probe: building soon %S)\n", C.Edition.Work.Title);
        probeGenre.CopyToNest = (gen, C, N, syncing, meth) =>
        {
            f.WriteTo(OUT, "(probe: copy %S to nest %p, syncing %d, methodology %d)\n",
                C.Edition.Work.Title, N.Location, syncing, meth.Methodology);
            return 7;
        };
        probeGenre.Document = (gen, C, dest, sitemap) =>
            f.WriteTo(OUT, "(probe: document %S to %p with %f)\n", C.Edition.Work.Title, dest, sitemap);
        probeGenre.Modernise = (gen, C, o) =>
        {
            if (Str.Eq(C.Edition.Work.Title, T("Modern")))
            {
                f.WriteTo(o, "modernised\n");
                return true;
            }
            return false;
        };
        probeGenre.ReadSourceTextFor = (gen, C) => s.Words.Feeds.FeedText(T("Some source text, for the probe."));
        probeGenre.SearchNestFor = (gen, N, req, results) =>
        {
            foreach (var C in f.Memory.LoopOver<InbuildCopy>())
                if (C.NestOfOrigin == N && C.Edition.Work.Genre == probeGenre && Requirements.Meets(C.Edition, req))
                    Nests.AddSearchResult(results, N, C, req);
        };
        f.WriteTo(OUT, "genres:");
        foreach (var G in f.Memory.LoopOver<InbuildGenre>())
            f.WriteTo(OUT, " %S/%S/%d", Genres.Name(G), Genres.MetadataTypeName(G), Genres.StoredInNests(G));
        f.WriteTo(OUT, "\nby name: %S %d %d %d; equivalent %d %d %d\n", Genres.Name(Genres.ByName(s, T("PROBE"))),
            Genres.ByName(s, T("nope")) is null, Genres.StoredInNests(null), Genres.Name(null) is null,
            Genres.Equivalent(s.ExtensionGenre, s.ExtensionBundleGenre),
            Genres.Equivalent(s.KitGenre, s.KitGenre), Genres.Equivalent(s.KitGenre, s.LanguageGenre));
        f.WriteTo(OUT, "phase %S; vm %S; pipeline %S\n", Supervisor.PhaseName(s.InbuildPhase),
            TargetVMs.GetFullFormatText(Supervisor.CurrentVM(s)), s.InterPipelineName);
        WorksSection();
        EditionsSection();
        RequirementsSection();
        NestsSection();
        GraphsSection();
        BuildingSection();
        MetadataSection();
        RegistriesSection();
    }

    private InbuildCopy FileCopy(string title, string author, string version, string file, InbuildNest? N)
    {
        var work = Works.New(probeGenre, T(title), T(author));
        var E = Editions.New(work, VersionNumbers.FromText(T(version)));
        return Copies.NewInFile(s, E, Filenames.FromText(T(file)), N);
    }

    private InbuildCopy PathCopy(string title, string author, string version, string path, InbuildNest? N)
    {
        var work = Works.New(probeGenre, T(title), T(author));
        var E = Editions.New(work, VersionNumbers.FromText(T(version)));
        return Copies.NewInPath(s, E, Pathnames.FromText(T(path)), N);
    }

    private static int Sign(int n) => n > 0 ? 1 : n < 0 ? -1 : 0;

    // ------------------------------------------------------------------------
    // Section 1: works

    private void WorkLine(TextStream ti, TextStream an)
    {
        var W = Works.New(probeGenre, ti, an);
        f.WriteTo(OUT, "work '%S' by '%S' -> '%S' by '%S', hash %d; %%X: %X; %%<X: %<X; write: ",
            W.RawTitle, W.RawAuthorName, W.Title, W.AuthorName, W.InbuildWorkHashCode, W, W);
        Works.Write(OUT, W);
        var R = Works.NewRaw(probeGenre, ti, an);
        var mixed = Str.Duplicate(ti);
        Works.NormaliseCasingMixed(mixed);
        f.WriteTo(OUT, "; raw '%S' hash %d; mixed '%S'; SR %d BI %d\n",
            R.Title, R.InbuildWorkHashCode, mixed, Works.IsStandardRules(s, W), Works.IsBasicInform(s, W));
    }

    private void WorksSection()
    {
        f.WriteTo(OUT, "== works\n");
        string[] pairs =
        [
            "locksmith", "emily short",
            "Every word COUNTS", "x-y (z) w",
            "PDQ Bach", "Marc DuQuesne",
            "Standard Rules", "Graham Nelson",
            "standard rules", "GRAHAM NELSON",
            "Basic Inform", "graham nelson",
            "", "",
            "a-b(c d", "  lead",
            "Locksmith", "Emily Short",
        ];
        InbuildWork? prev = null;
        for (var i = 0; i < pairs.Length; i += 2)
        {
            WorkLine(T(pairs[i]), T(pairs[i + 1]));
            var W = Works.New(probeGenre, T(pairs[i]), T(pairs[i + 1]));
            if (prev is not null)
                f.WriteTo(OUT, "  match previous %d, cmp previous %d\n", Works.Match(W, prev), Sign(Works.Cmp(W, prev)));
            prev = W;
        }
        WorkLine(T("éclair ÿes"), T("zoë"));
        var w = Works.New(probeGenre, T("Jane's \"Book\" & <Co> 100%"), T("O'Brien"));
        Works.WriteToHtmlFile(f, OUT, w, true);
        f.WriteTo(OUT, "\n");
        Works.WriteToHtmlFile(f, OUT, w, false);
        f.WriteTo(OUT, "\n");
        Works.WriteLinkToHtmlFile(s, OUT, w);
        f.WriteTo(OUT, "\n");
        Works.WriteLinkToHtmlFile(s, OUT, Works.New(probeGenre, T("Standard Rules"), T("Graham Nelson")));
        f.WriteTo(OUT, "\n");
        Works.BeginExtensionLink(f, OUT, w, null);
        Works.EndExtensionLink(f, OUT, w);
        f.WriteTo(OUT, "\n");
        Works.BeginExtensionLink(f, OUT, w, T("A rubric"));
        Works.EndExtensionLink(f, OUT, w);
        f.WriteTo(OUT, "\n");
        f.WriteTo(OUT, "%%X of null: %X; %%<X of null: %<X\n", null, null);
    }

    // ------------------------------------------------------------------------
    // Section 2: editions

    private void EditionsSection()
    {
        f.WriteTo(OUT, "== editions\n");
        string[] versions = ["", "1", "3.1-alpha+6B34", "2.1.0", "10/171231", "1.2.3.4"];
        string?[] compats = [null, "for Glulx only", "not for 32-bit", "for Inform6 version 8"];
        InbuildEdition? prev = null;
        foreach (var version in versions)
        {
            var work = Works.New(probeGenre, T("Marbles"), T("Steve Hogarth"));
            var E = Editions.New(work, VersionNumbers.FromText(T(version)));
            foreach (var compat in compats)
            {
                var C = compat is not null ? s.Arch.Compatibility.FromText(T(compat)) : Compatibility.All();
                f.WriteTo(OUT, "'%s' / %s: ", version, compat ?? "all");
                if (C is null)
                {
                    f.WriteTo(OUT, "(unreadable)\n");
                    continue;
                }
                E.Compatibility = C;
                Editions.Inspect(s, OUT, E);
                f.WriteTo(OUT, " | ");
                Editions.WriteCanonicalLeaf(s, OUT, E);
                Editions.SetCanonicalLeavesHaveVersions(s, false);
                f.WriteTo(OUT, " | ");
                Editions.WriteCanonicalLeaf(s, OUT, E);
                Editions.SetCanonicalLeavesHaveVersions(s, true);
                f.WriteTo(OUT, "\n");
            }
            if (prev is not null) f.WriteTo(OUT, "  cmp previous %d\n", Sign(Editions.Cmp(E, prev)));
            prev = E;
        }
    }

    // ------------------------------------------------------------------------
    // Section 3: requirements

    private void RequirementsSection()
    {
        f.WriteTo(OUT, "== requirements\n");
        string[] texts =
        [
            "", "all", "genre=kit", "genre=KIT", "genre=probe", "genre=nope",
            "title=Locksmith,author=Emily Short", "version=6.1-alpha.2", "min=6.1,max=17.2", "max=2",
            "foo", "foo=", "=bar", " title = Marbles , author = steve hogarth ", "title=a,genre=zz,version=bad",
            "term=value", "min=bad,max=bad2", "all,all", ",title=x", "title=x,", "title=Marbles,min=2.1",
            "author=Steve Hogarth,max=3", "genre=extension", "version=3",
        ];
        string[] vs = ["", "2.1.0", "3.1-alpha+6B34", "17"];
        var eds = vs.Select(v => Editions.New(Works.New(probeGenre, T("Marbles"), T("Steve Hogarth")),
            VersionNumbers.FromText(T(v)))).ToArray();
        var reqs = new List<InbuildRequirement>();
        foreach (var text in texts)
        {
            var errors = Str.New();
            var req = Requirements.FromText(s, T(text), errors);
            reqs.Add(req);
            f.WriteTo(OUT, "'%s' -> ", text);
            Requirements.Write(f, OUT, req);
            f.WriteTo(OUT, " errors '%S' meets", errors);
            foreach (var E in eds) f.WriteTo(OUT, " %d", Requirements.Meets(E, req));
            f.WriteTo(OUT, "\n");
        }
        f.WriteTo(OUT, "null -> ");
        Requirements.Write(f, OUT, null);
        f.WriteTo(OUT, " meets %d\n", Requirements.Meets(eds[0], null));
        f.WriteTo(OUT, "trumps:");
        for (var i = 0; i < reqs.Count; i++)
            for (var j = 0; j < reqs.Count; j++)
                if (Requirements.Trumps(reqs[i], reqs[j])) f.WriteTo(OUT, " %d>%d", i, j);
        f.WriteTo(OUT, "\n");
        f.WriteTo(OUT, "trumps with null: %d %d\n", Requirements.Trumps(reqs[0], null), Requirements.Trumps(null, reqs[0]));
        var A = Requirements.AnyVersionOf(Works.New(probeGenre, T("Marbles"), T("")));
        var G = Requirements.AnythingOfGenre(probeGenre);
        Requirements.Write(f, OUT, A);
        f.WriteTo(OUT, " / ");
        Requirements.Write(f, OUT, G);
        f.WriteTo(OUT, " / %d %d\n", Requirements.Trumps(A, G), Requirements.Trumps(G, A));
    }

    // ------------------------------------------------------------------------
    // Section 4: nests and searching

    private void NestsSection()
    {
        f.WriteTo(OUT, "== nests\n");
        for (var t = 0; t <= 6; t++) f.WriteTo(OUT, "tag %d: %S\n", t, Nests.TagName(t));
        var N1 = Nests.New(Pathnames.FromText(T("nests/one")));
        var N2 = Nests.New(Pathnames.FromText(T("nests/one")));
        var N3 = Nests.New(Pathnames.FromText(T("nests/three")));
        f.WriteTo(OUT, "tag %d protected %d deprecated %d at %p\n", Nests.GetTag(N1),
            Nests.IsProtected(N1), Nests.IsDeprecated(N1), Nests.GetLocation(N1));
        Nests.Protect(N1);
        Nests.Deprecate(N1);
        Nests.SetTag(N1, Nests.GenericNestTag);
        f.WriteTo(OUT, "tag %d protected %d deprecated %d; null: %d %d %d\n", Nests.GetTag(N1),
            Nests.IsProtected(N1), Nests.IsDeprecated(N1),
            Nests.GetTag(null), Nests.IsProtected(null), Nests.IsDeprecated(null));
        var L = new List<InbuildNest>();
        Nests.AddToSearchSequence(f, L, N1);
        Nests.AddToSearchSequence(f, L, N1);
        Nests.AddToSearchSequence(f, L, N2);
        Nests.AddToSearchSequence(f, L, N3);
        f.WriteTo(OUT, "search sequence length %d\n", L.Count);

        var M = Nests.New(Pathnames.FromText(T("nests/materials")));
        Nests.SetTag(M, Nests.MaterialsNestTag);
        var E = Nests.New(Pathnames.FromText(T("nests/external")));
        Nests.SetTag(E, Nests.ExternalNestTag);
        var I = Nests.New(Pathnames.FromText(T("nests/internal")));
        Nests.SetTag(I, Nests.InternalNestTag);
        FileCopy("Marbles", "Steve Hogarth", "2", "nests/internal/Marbles-v2.i7x", I);
        FileCopy("Marbles", "Steve Hogarth", "5", "nests/internal/Marbles-v5.i7x", I);
        FileCopy("Marbles", "Steve Hogarth", "1", "nests/external/Marbles.i7x", E);
        FileCopy("Marbles", "Steve Hogarth", "3", "nests/external/Marbles-v3.i7x", E);
        FileCopy("Marbles", "Steve Hogarth", "3", "nests/external/Marbles-v3b.i7x", E);
        FileCopy("Snooker", "Steve Hogarth", "", "nests/materials/Snooker.i7x", M);
        FileCopy("Marbles", "Steve Hogarth", "0.5", "nests/materials/Marbles.i7x", M);
        string[] rs = ["title=Marbles", "title=Marbles,min=2", "title=Marbles,max=2.5",
            "title=Marbles,min=4", "title=Nothing", "author=Steve Hogarth"];
        List<InbuildNest>[] orders = [[M, E, I], [I, E], []];
        foreach (var r in rs)
        {
            var req = Requirements.FromText(s, T(r), null);
            for (var o = 0; o < 3; o++)
            {
                var R = Nests.SearchForBest(s, req, orders[o]);
                f.WriteTo(OUT, "best %s in order %d: ", r, o);
                if (R is not null)
                {
                    Copies.WriteCopy(OUT, R.Copy);
                    f.WriteTo(OUT, " at %f from %S nest", R.Copy.LocationIfFile, Nests.TagName(R.Nest.TagValue));
                }
                else
                {
                    f.WriteTo(OUT, "none");
                }
                f.WriteTo(OUT, "\n");
            }
        }
        Supervisor.SetVerbosity(s, 3);
        var req2 = Requirements.FromText(s, T("title=Marbles,min=2"), null);
        var results = new List<InbuildSearchResult>();
        Nests.SearchFor(s, req2, orders[0], results);
        var best = Nests.SearchForBest(s, req2, orders[1]);
        f.WriteTo(OUT, "found by: ");
        Requirements.Write(f, OUT, best!.Copy.FoundBy);
        f.WriteTo(OUT, "\n");
        Nests.SearchForBest(s, req2, orders[2]);
        Supervisor.SetVerbosity(s, 0);
    }

    // ------------------------------------------------------------------------
    // Section 5: build graphs

    private void GraphsSection()
    {
        f.WriteTo(OUT, "== graphs\n");
        var P = PathCopy("Project", "", "", "work/Project.inform", null);
        var A = FileCopy("Alpha", "Ann", "1", "work/Alpha.i7x", null);
        var B = PathCopy("Beta", "Bob", "2.0", "work/Project.inform/Beta", null);
        var C = FileCopy("Gamma", "Cy", "", "work/Project.inform/Sub/Gamma.i7x", null);
        var D = FileCopy("English", "", "", "work/English.i7x", null);
        var F = Graphs.FileVertex(s, Filenames.FromText(T("work/Project.inform/Build/output.ulx")));
        var F2 = Graphs.FileVertex(s, Filenames.FromText(T("elsewhere/out.z8")));
        var R = Graphs.ReqVertex(s, Requirements.FromText(s, T("genre=probe,title=Missing,author=Nobody,min=2"), null));
        var R2 = Graphs.ReqVertex(s, Requirements.FromText(s, T("genre=probe,title=Absent,author=Nobody"), null));
        Graphs.NeedThisToBuild(P.Vertex, F);
        Graphs.NeedThisToBuild(P.Vertex, A.Vertex);
        Graphs.NeedThisToBuild(P.Vertex, F);
        Graphs.NeedThisToUse(P.Vertex, B.Vertex);
        Graphs.NeedThisToUse(P.Vertex, D.Vertex);
        Graphs.NeedThisToBuild(F, C.Vertex);
        Graphs.NeedThisToBuild(F, R);
        Graphs.NeedThisToUse(A.Vertex, R2);
        Graphs.NeedThisToUse(A.Vertex, B.Vertex);
        Graphs.NeedThisToUse(A.Vertex, B.Vertex);
        Graphs.NeedThisToBuild(B.Vertex, F2);
        Graphs.NeedThisToUse(C.Vertex, A.Vertex);
        f.WriteTo(OUT, "can be built: %d\n", Graphs.CanBeBuilt(P.Vertex));
        Graphs.Describe(s, OUT, P.Vertex, true);
        Graphs.Describe(s, OUT, F, true);
        Graphs.Describe(s, OUT, R, false);
        Graphs.DescribeVertex(f, OUT, null);
        f.WriteTo(OUT, "\n");
        Supervisor.SetVerbosity(s, 1);
        Graphs.Describe(s, OUT, P.Vertex, true);
        Supervisor.SetVerbosity(s, 0);
        for (var u = 0; u < 2; u++)
            for (var p = 0; p < 2; p++)
            {
                f.WriteTo(OUT, "-- needs uses_only %d paths %d\n", u, p);
                Graphs.ShowNeeds(s, OUT, P.Vertex, u != 0, p != 0);
            }
        for (var u = 0; u < 2; u++)
        {
            // Upstream prints the count after the missing items, which are written first
            var missing = Str.New();
            var n = Graphs.ShowMissing(s, missing, P.Vertex, u != 0);
            f.WriteTo(OUT, "%S-- missing uses_only %d: %d\n", missing, u, n);
        }
        f.WriteTo(OUT, "-- show graph\n");
        Copies.ShowGraph(OUT, P);
        f.WriteTo(OUT, "-- show needs\n");
        Copies.ShowNeeds(OUT, A, false, true);
        f.WriteTo(OUT, "-- show missing\n");
        Copies.ShowMissing(OUT, B, false);
        Copies.ShowMissing(OUT, A, true);
        var BM = BuildMethodologies.New(Pathnames.FromText(T("tools")), true, BuildMethodologies.DryRunMethodology);
        f.WriteTo(OUT, "-- archive\n");
        Copies.Archive(OUT, P, Nests.New(Pathnames.FromText(T("work"))), BM);
        Copies.Archive(OUT, B, Nests.New(Pathnames.FromText(T("work"))), BM);
        Graphs.Archive(s, OUT, P.Vertex, Nests.New(Pathnames.FromText(T("archive"))), BM);
        f.WriteTo(OUT, "-- copy to, document, modernise\n");
        f.WriteTo(OUT, "copy to returns %d\n", Copies.CopyTo(A, Nests.New(Pathnames.FromText(T("dest"))), true, BM));
        f.WriteTo(OUT, "copy to null nest returns %d\n", Copies.CopyTo(A, null, true, BM));
        Copies.Document(A, Pathnames.FromText(T("docs")), Filenames.FromText(T("sitemap.txt")));
        Copies.Modernise(OUT, A);
        Copies.Modernise(OUT, FileCopy("Modern", "Mo", "", "work/Modern.i7x", null));
        Copies.OverwriteError(A, null);
        f.WriteTo(OUT, "-- source text\n");
        f.WriteTo(OUT, "read %d\n", Copies.SourceTextHasBeenRead(A));
        var W = Copies.GetSourceText(A, T("probe"));
        f.WriteTo(OUT, "read %d: %W\n", Copies.SourceTextHasBeenRead(A), W);
        W = Copies.GetSourceText(A, T("probe"));
        f.WriteTo(OUT, "again: %W\n", W);
        Copies.AttachError(s, B, CopyErrors.NewT(CopyErrors.ExtRaneousCe, -1, T("stuff")));
        W = Copies.GetSourceText(B, T("probe"));
        f.WriteTo(OUT, "with errors: %d\n", Wordings.Nonempty(W));
        f.WriteTo(OUT, "origin %d %d\n", Copies.Origin(A) is null, Copies.Origin(null) is null);
    }

    // ------------------------------------------------------------------------
    // Section 6: incremental building

    private static TextStream? NameOf(BuildStep S) =>
        S.Vertex.AsCopy is not null ? S.Vertex.AsCopy.Edition.Work.Title : Filenames.GetLeafname(S.Vertex.AsFile);

    private bool ProbeCommand(BuildSkill skill, BuildStep S, TextStream command, BuildMethodology BM,
        List<InbuildNest>? searchList)
    {
        var name = NameOf(S);
        if (Str.Eq(name, T("fail"))) f.WriteTo(command, "false");
        else if (Str.Eq(name, T("silent"))) { }
        else f.WriteTo(command, "true %S", name);
        return true;
    }

    private bool ProbeInternal(BuildSkill skill, BuildStep S, BuildMethodology BM, List<InbuildNest>? searchList)
    {
        var name = NameOf(S);
        f.WriteTo(OUT, "(probe: internally building %S, release %d)\n", name, S.ForRelease);
        return !Str.Eq(name, T("fail"));
    }

    private void BuildingSection()
    {
        f.WriteTo(OUT, "== building\n");
        probeSkill = BuildSteps.NewSkill(s, T("probe skill"));
        probeSkill.Command = ProbeCommand;
        probeSkill.Internal = ProbeInternal;
        var VM = s.Arch.TargetVMs.Find(T("Inform6/32d"));
        var Tc = FileCopy("Target", "", "", "nofile/target.x", null);
        var X1 = Graphs.FileVertex(s, Filenames.FromText(T("nofile/x1")));
        var X2 = Graphs.FileVertex(s, Filenames.FromText(T("nofile/fail")));
        var X3 = Graphs.FileVertex(s, Filenames.FromText(T("nofile/x3")));
        var X4 = Graphs.FileVertex(s, Filenames.FromText(T("nofile/silent")));
        var X5 = Graphs.FileVertex(s, Filenames.FromText(T("nofile/x5")));
        Graphs.NeedThisToBuild(Tc.Vertex, X1);
        Graphs.NeedThisToBuild(Tc.Vertex, X4);
        Graphs.NeedThisToBuild(X1, X3);
        Graphs.NeedThisToUse(X1, X5);
        Graphs.NeedThisToBuild(X4, X3);
        BuildSteps.Attach(Tc.Vertex, probeSkill, true, VM, null, Tc);
        BuildSteps.Attach(X1, probeSkill, false, null, null, null);
        BuildSteps.Attach(X3, probeSkill, false, VM, null, null);
        BuildSteps.Attach(X4, probeSkill, false, null, null, null);
        BuildSteps.Attach(X5, probeSkill, false, null, null, null);
        var tools = Pathnames.FromText(T("tools"));
        var dry = BuildMethodologies.New(tools, false, BuildMethodologies.DryRunMethodology);
        var shell = BuildMethodologies.New(tools, false, BuildMethodologies.ShellMethodology);
        var internalBM = BuildMethodologies.StayInCurrentProcess();
        f.WriteTo(OUT, "dry tools: %f %f %f %f\n", dry.ToInter, dry.ToInform6, dry.ToInform7, dry.ToInblorb);
        var tangled = BuildMethodologies.New(tools, true, BuildMethodologies.DryRunMethodology);
        f.WriteTo(OUT, "tangled tools: %f %f %f %f\n", tangled.ToInter, tangled.ToInform6, tangled.ToInform7, tangled.ToInblorb);
        f.WriteTo(OUT, "internal tools: %f %f\n", internalBM.ToInter, internalBM.ToInblorb);
        f.WriteTo(OUT, "-- build, dry\n");
        f.WriteTo(OUT, "result %d\n", IncrementalBuild.Build(s, OUT, Tc.Vertex, dry));
        IncrementalBuild.EnableTrace(s);
        f.WriteTo(OUT, "-- build, dry, traced\n");
        f.WriteTo(OUT, "result %d\n", IncrementalBuild.Build(s, OUT, Tc.Vertex, dry));
        f.WriteTo(OUT, "-- rebuild, shell\n");
        f.WriteTo(OUT, "result %d\n", IncrementalBuild.Rebuild(s, OUT, Tc.Vertex, shell));
        f.WriteTo(OUT, "-- rebuild, internal\n");
        f.WriteTo(OUT, "result %d\n", IncrementalBuild.Rebuild(s, OUT, Tc.Vertex, internalBM));
        X3.NeverBuildThis = true;
        X1.AlwaysBuildThis = true;
        Tc.Vertex.AlwaysBuildDependencies = true;
        f.WriteTo(OUT, "-- build with flags\n");
        f.WriteTo(OUT, "result %d\n", IncrementalBuild.Build(s, OUT, Tc.Vertex, dry));
        Tc.Vertex.AlwaysBuildDependencies = false;
        Graphs.NeedThisToBuild(X1, X2);
        BuildSteps.Attach(X2, probeSkill, false, null, null, null);
        f.WriteTo(OUT, "-- build failing, shell\n");
        f.WriteTo(OUT, "result %d\n", IncrementalBuild.Build(s, OUT, Tc.Vertex, shell));
        f.WriteTo(OUT, "-- build failing, internal\n");
        f.WriteTo(OUT, "result %d\n", IncrementalBuild.Rebuild(s, OUT, Tc.Vertex, internalBM));
        f.WriteTo(OUT, "-- copies build\n");
        Copies.Build(OUT, Tc, dry);
        Copies.Rebuild(OUT, Tc, dry);
        f.WriteTo(OUT, "-- kit\n");
        var K = PathCopy("ProbeKit", "", "1.2", "nest/Inter/Probe Kit", null);
        var KB = Graphs.FileVertex(s, Filenames.FromText(T("nest/Inter/Probe Kit/arch-32d.interb")));
        Graphs.NeedThisToBuild(K.Vertex, KB);
        BuildSteps.Attach(KB, s.BuildKitUsingInterSkill, false, VM, null, K);
        BuildSteps.Attach(KB, s.BuildKitUsingInterSkill, false, null, s.Arch.Architectures.FromCodename(T("16")), K);
        f.WriteTo(OUT, "result %d\n", IncrementalBuild.Rebuild(s, OUT, K.Vertex, tangled));
        f.WriteTo(OUT, "result %d\n", IncrementalBuild.Rebuild(s, OUT, K.Vertex, dry));
        f.WriteTo(OUT, "result %d\n", IncrementalBuild.Rebuild(s, OUT, K.Vertex, internalBM));
        f.WriteTo(OUT, "time comparisons: %d %d %d %d %d\n",
            IncrementalBuild.TimeCmp(Platform.NeverTime, Platform.NeverTime),
            IncrementalBuild.TimeCmp(Platform.NeverTime, 100),
            IncrementalBuild.TimeCmp(100, Platform.NeverTime),
            IncrementalBuild.TimeCmp(100, 200), IncrementalBuild.TimeCmp(300, 200));
        f.WriteTo(OUT, "skills: %S, %S, %S, %S, %S\n", s.BuildKitUsingInterSkill.Name,
            s.CodeGenerateUsingInterSkill.Name, s.CompileUsingInform7Skill.Name,
            s.CompileUsingInform6Skill.Name, s.PackageUsingInblorbSkill.Name);
    }

    // ------------------------------------------------------------------------
    // Section 7: metadata, licences, copy errors, inspection

    private void MetadataCase(InbuildGenre G, string title, string author, string file, bool repairing)
    {
        var work = Works.New(G, T(title), T(author));
        var E = Editions.New(work, VersionNumbers.Null());
        var C = Copies.NewInFile(s, E, Filenames.FromText(T(file)), null);
        var rt = repairing ? Str.New() : null;
        var ra = repairing ? Str.New() : null;
        JsonMetadata.ReadMetadataFile(C, Filenames.FromText(T(file)), rt, ra);
        f.WriteTo(OUT, "-- %s (%S, '%s' by '%s'%s): version %v, compatibility ", file, G.GenreName,
            title, author, repairing ? ", repairing" : "", C.Edition.Version);
        s.Arch.Compatibility.Write(OUT, C.Edition.Compatibility);
        if (repairing) f.WriteTo(OUT, ", repairing '%S' by '%S'", rt, ra);
        f.WriteTo(OUT, ", record %d\n", C.MetadataRecord is not null);
        Copies.ListAttachedErrors(OUT, C);
        Json.Encode(OUT, Licences.ToJson(C.Licence));
        f.WriteTo(OUT, "read from JSON %d modified %d\n", C.Licence.ReadFromJson, C.Licence.Modified);
    }

    private void MetadataSection()
    {
        f.WriteTo(OUT, "== metadata\n");
        MetadataCase(s.KitGenre, "CastrovalvaKit", "", "metadata/kit-ok.json", false);
        MetadataCase(s.KitGenre, "OtherKit", "", "metadata/kit-ok.json", false);
        MetadataCase(s.KitGenre, "OtherKit", "", "metadata/kit-ok.json", true);
        MetadataCase(s.ExtensionGenre, "Locksmith", "Emily Short", "metadata/kit-ok.json", false);
        MetadataCase(s.KitGenre, "BadKit", "", "metadata/syntax.json", false);
        MetadataCase(s.KitGenre, "BadKit", "", "metadata/invalid.json", false);
        MetadataCase(s.ExtensionGenre, "Locksmith", "Emily Short", "metadata/extension.json", false);
        MetadataCase(s.ExtensionGenre, "Locksmith", "Someone Else", "metadata/extension.json", false);
        MetadataCase(s.ExtensionGenre, "", "", "metadata/extension.json", false);
        MetadataCase(s.LanguageGenre, "Locksmith", "Emily Short", "metadata/extension.json", false);
        MetadataCase(s.ProjectBundleGenre, "Locksmith", "Emily Short", "metadata/extension.json", false);
        MetadataCase(probeGenre, "Locksmith", "Emily Short", "metadata/extension.json", false);
        MetadataCase(s.KitGenre, "NeedyKit", "", "metadata/needs.json", false);
        MetadataCase(s.KitGenre, "BadVersionKit", "", "metadata/badversion.json", false);
        MetadataCase(s.KitGenre, "RangeKit", "", "metadata/range.json", false);
        MetadataCase(s.KitGenre, "CompatKit", "", "metadata/badcompat.json", false);
        MetadataCase(s.ExtensionGenre, "Rights", "Holder", "metadata/rights-ok.json", false);
        MetadataCase(s.ExtensionGenre, "Rights", "Holder", "metadata/rights-bad.json", false);
        MetadataCase(s.ExtensionGenre, "Rights", "Holder", "metadata/rights-deprecated.json", false);
        MetadataCase(s.ExtensionGenre, "Rights", "Holder", "metadata/rights-partial.json", false);
        MetadataCase(s.LanguageGenre, "Elvish", "", "metadata/language.json", false);

        f.WriteTo(OUT, "== licences\n");
        var C = FileCopy("Licensed", "Lee", "1", "work/Licensed.i7x", null);
        var L = C.Licence;
        Json.Encode(OUT, Licences.ToJson(L));
        Licences.SetLicence(L, null);
        Licences.SetOwner(L, T("Unknown"));
        Licences.SetDate(L, 1970);
        Licences.SetRevisionDate(L, 0);
        Licences.SetOriginURL(L, null);
        Licences.SetRightsHistory(L, null);
        f.WriteTo(OUT, "modified %d\n", L.Modified);
        Licences.SetLicence(L, f.LicenceData.FromSpdxId(T("MIT")));
        Licences.SetOwner(L, T("Lee"));
        Licences.SetDate(L, 2001);
        Licences.SetRevisionDate(L, 2020);
        Licences.SetOriginURL(L, T("https://example.org/x"));
        Licences.SetRightsHistory(L, T("Once upon a time."));
        f.WriteTo(OUT, "modified %d\n", L.Modified);
        Json.Encode(OUT, Licences.ToJson(L));

        f.WriteTo(OUT, "== copy errors\n");
        var X = FileCopy("Erroneous", "Errol", "4.5.6", "work/Erroneous.i7x", null);
        X.Edition.Compatibility = s.Arch.Compatibility.FromText(T("for Glulx only"))!;
        for (var cat = CopyErrors.OpenFailedCe; cat <= CopyErrors.LanguageDeficientCe; cat++)
        {
            var CE = CopyErrors.NewTF(cat, -1, T("details"), Filenames.FromText(T("work/details.txt")));
            CE.DetailsN = 77;
            Copies.AttachError(s, X, CE);
        }
        var word = WideText.FromString("Supercalifragilistic");
        for (var sub = 0; sub <= 7; sub++)
            Copies.AttachError(s, X, CopyErrors.NewWT(CopyErrors.LexerCe, sub, word, T("lexer details")));
        for (var sub = 0; sub <= 40; sub++)
            Copies.AttachError(s, X, CopyErrors.NewT(CopyErrors.SyntaxCe, sub, T("syntax details")));
        Copies.AttachWarning(s, X, CopyErrors.NewT(CopyErrors.ExtMiswordedCe, -1, T("a warning")));
        Copies.AttachWarning(s, X, CopyErrors.NewN(CopyErrors.ExtTitleTooLongCe, -1, 99));
        Copies.Inspect(OUT, null, X);
        Copies.ListAttachedWarnings(OUT, X);
        Copies.ListAttachedErrorsToHtml(OUT, FileCopy("Small", "Sam", "", "work/Small.i7x", null));
        var Y = PathCopy("Pathy", "", "", "work/Pathy", null);
        Copies.AttachError(s, Y, CopyErrors.NewF(CopyErrors.OpenFailedCe, -1, Filenames.FromText(T("work/Pathy/x"))));
        Copies.AttachWarning(s, Y, CopyErrors.NewT(CopyErrors.ExtMiswordedCe, -1, T("one warning")));
        Copies.ListAttachedErrorsToHtml(OUT, Y);
        Copies.Inspect(OUT, null, Y);
        Copies.Inspect(OUT, null, FileCopy("Clean", "Clem", "", "work/Clean.i7x", null));
        var obj = Json.NewObject();
        Copies.Inspect(OUT, obj, Y);
        Copies.Inspect(OUT, obj, FileCopy("Clean", "Clem", "2.1", "work/Clean.i7x", null));
        Copies.Inspect(OUT, obj, PathCopy("Anonymous", "", "", "work/Anon", null));
        Json.Encode(OUT, obj);
        f.WriteTo(OUT, "\n");
    }

    // ------------------------------------------------------------------------
    // Section 8: registries

    private void RegistriesSection()
    {
        f.WriteTo(OUT, "== registries\n");
        var R = Registries.New(s, Pathnames.FromText(T("registry")));
        f.WriteTo(OUT, "payloads at %p\n", R.Nest.Location);
        f.WriteTo(OUT, "read %d\n", Registries.ReadRoster(R));
        Registries.Build(R);
        foreach (var o in (string[])["registry/index.html", "registry/list.txt"])
        {
            f.WriteTo(OUT, "-- %s\n", o);
            TextFiles.WriteFileContents(f, OUT, Filenames.FromText(T(o)));
        }
        foreach (var bad in (string[])["nosuchregistry", "badroster", "invalidroster"])
        {
            var B = Registries.New(s, Pathnames.FromText(T(bad)));
            f.WriteTo(OUT, "read %s: %d\n", bad, Registries.ReadRoster(B));
        }
        foreach (var escape in (string[])["", "neither", "quotes", "spaces", "both", "wrong"])
        {
            f.WriteTo(OUT, "escape %s: ", escape);
            Registries.WriteEscaped(f, OUT, T("Jo's  big 'x' y"), T(escape));
            f.WriteTo(OUT, "\n");
        }
        Registries.PreprocessHtml(s, Filenames.FromText(T("preprocessed/one.html")),
            Filenames.FromText(T("pages/one.html")), T("linux"));
        Registries.PreprocessHtml(s, Filenames.FromText(T("preprocessed/two.html")),
            Filenames.FromText(T("pages/two.html")), T("macos"));
        Registries.PreprocessHtml(s, Filenames.FromText(T("preprocessed/two-linux.html")),
            Filenames.FromText(T("pages/two.html")), T("linux"));
        foreach (var pp in (string[])["preprocessed/one.html", "preprocessed/two.html", "preprocessed/two-linux.html"])
        {
            f.WriteTo(OUT, "-- %s\n", pp);
            TextFiles.WriteFileContents(f, OUT, Filenames.FromText(T(pp)));
        }
    }
}
