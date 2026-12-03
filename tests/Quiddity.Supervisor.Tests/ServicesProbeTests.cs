using System.Text;
using Quiddity.Arch;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Literate;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Supervisor.Tests;

/// <summary>
/// The services for each genre (supervisor Chapter 5) beyond what <c>inbuild</c>'s
/// command line shows: a C# copy of <c>Data/services-probe.c</c>, an oracle probe which
/// makes a project with kits, extensions and languages and prints what the services
/// say about them, with the debugging log on standard output. The transcripts must
/// match (<c>Data/services-probe.txt</c>, recorded by <c>Data/services-probe.sh</c>).
/// </summary>
[Collection("Working directory")]
public sealed class ServicesProbeTests
{
    private FoundationModule f = null!;
    private SupervisorModule s = null!;
    private WordsModule words = null!;
    private TextStream OUT = null!;

    [Fact]
    public void MatchesProbe()
    {
        var root = Path.Combine(Path.GetTempPath(), "quiddity-services-" + Guid.NewGuid().ToString("N"));
        GenreCases.CopyInternal(root);
        var genres = Path.Combine(InbuildRunner.DataDirectory, "genres", "fixtures");
        GenreCases.CopyDirectory(Path.Combine(genres, "projects"), Path.Combine(root, "projects"));
        GenreCases.CopyDirectory(Path.Combine(genres, "nest"), Path.Combine(root, "nest"));
        var output = Streams.NewInMemory();
        var saved = Environment.CurrentDirectory;
        try
        {
            Environment.CurrentDirectory = root;
            f = new FoundationModule(output, output, InbuildTool.InbuildTool.Identity) { PlatformName = "linux" };
            f.Shell.CommandQuoteCharacter = '\'';
            Run();
        }
        catch (Exception e) when (e is FatalErrorException or InternalErrorException)
        {
            f.ExitCodeFor(e);
        }
        finally
        {
            Environment.CurrentDirectory = saved;
        }
        Directory.Delete(root, true);
        var expected = InbuildRunner.ReadText(Path.Combine(InbuildRunner.DataDirectory, "services-probe.txt"));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(output));
        var e1 = expected.Split('\n');
        var a1 = actual.Split('\n');
        for (var i = 0; i < Math.Min(e1.Length, a1.Length); i++)
            Assert.True(e1[i] == a1[i], $"line {i + 1}:\nexpected: {e1[i]}\nactual:   {a1[i]}");
        Assert.Equal(e1.Length, a1.Length);
    }

    private static TextStream T(string text) => Str.NewFromWideString(text);

    private static int Sign(int n) => n > 0 ? 1 : n < 0 ? -1 : 0;

    private static int B(bool b) => b ? 1 : 0;

    private bool ProbeLoadPreform(InformLanguage L)
    {
        var F = Filenames.In(Languages.PathToBundle(L), T("Syntax.preform"));
        return words.LoadPreform.Load(F, L) != 0;
    }

    private void ShowKit(InformKit K)
    {
        f.WriteTo(OUT, "kit %S: attach at %S, priority %d, Main %d, nl %d, index %S\n",
            K.AsCopy.Edition.Work.Title, K.AttachmentPoint, K.Priority, B(K.DefinesMain), B(K.SupportsNl),
            K.IndexStructure);
        foreach (var ITTT in K.Ittt)
            f.WriteTo(OUT, "  ittt: if %S %d then %S\n", ITTT.IfName, B(ITTT.IfIncluded), ITTT.ThenName);
        foreach (var kd in K.KindDefinitions)
            f.WriteTo(OUT, "  kinds: %S\n", kd);
        foreach (var EA in K.Activations)
            f.WriteTo(OUT, "  activation: %S %d\n", EA.ElementName, B(EA.Activate));
        f.WriteTo(OUT, "  early source text:\n");
        Kits.EarlySourceText(OUT, K);
        f.WriteTo(OUT, "  flag? AMERICAN_DIALECT %d, TINY_FLAG %d, TINY_VALUE %d, nope %d\n",
            Flag(Kits.ConfigurationIsAFlag(K, T("american_dialect"))),
            Flag(Kits.ConfigurationIsAFlag(K, T("TINY_FLAG"))),
            Flag(Kits.ConfigurationIsAFlag(K, T("TINY_VALUE"))),
            Flag(Kits.ConfigurationIsAFlag(K, T("nope"))));
        Copies.ListAttachedErrors(OUT, K.AsCopy);
    }

    /// <summary>Upstream's TRUE, FALSE and NOT_APPLICABLE.</summary>
    private static int Flag(bool? b) => b is null ? 2 : b.Value ? 1 : 0;

    private void ShowExtension(InformProject proj, InformExtension E)
    {
        f.WriteTo(OUT, "extension ");
        Extensions.Write(f, OUT, E);
        f.WriteTo(OUT, ": rubric '%S', sort count '%S', words %d, standard %d, satisfies %d, literate %d\n",
            Extensions.GetRubric(E), Extensions.GetSortWordCount(E), Extensions.GetWordCount(E),
            B(Extensions.IsStandard(E)), B(Extensions.Satisfies(E)), B(E.HasLiterateSource));
        f.WriteTo(OUT, "  name '");
        Extensions.WriteNameToFile(E, OUT);
        f.WriteTo(OUT, "' author '");
        Extensions.WriteAuthorToFile(E, OUT);
        f.WriteTo(OUT, "'; materials %p; nests %d; from project %d; corresponds %d; draws %d\n",
            Extensions.MaterialsPath(E), Extensions.NestList(s, E).Count, B(E.ReadIntoProject == proj),
            B(Extensions.CorrespondingTo(E.ReadIntoFile) == E), B(Projects.DrawsFromSourceFile(proj, E.ReadIntoFile)));
        var sl = Extensions.TopLineLocation(E);
        f.WriteTo(OUT, "  top line %d; inclusion %W\n", sl.LineNumber, Node.GetText(Extensions.GetInclusionSentence(E)));
        foreach (var req in E.Kits)
        {
            f.WriteTo(OUT, "  kit need: "); Requirements.Write(f, OUT, req); f.WriteTo(OUT, "\n");
        }
        foreach (var req in E.Extensions)
        {
            f.WriteTo(OUT, "  extension need: "); Requirements.Write(f, OUT, req); f.WriteTo(OUT, "\n");
        }
        foreach (var EA in E.Activations)
            f.WriteTo(OUT, "  activation: %S %d\n", EA.ElementName, B(EA.Activate));
        Copies.ListAttachedErrors(OUT, E.AsCopy);
    }

    private void ShowLanguage(string label, InformLanguage? L)
    {
        if (L is null) { f.WriteTo(OUT, "%s: none\n", label); return; }
        f.WriteTo(OUT, "%s: %S, iso ", label, L.AsCopy.Edition.Work.Title);
        Languages.WriteIsoCode(s, OUT, L);
        f.WriteTo(OUT, ", translated %S, cue %S, belongs to ", L.TranslatedName, L.NativeCue);
        Extensions.Write(f, OUT, L.BelongsTo);
        f.WriteTo(OUT, ", supports %d%d%d%d, person %d, instance %W\n",
            B(Languages.Supports(L, Languages.PlayedLsupport)), B(Languages.Supports(L, Languages.WrittenLsupport)),
            B(Languages.Supports(L, Languages.IndexedLsupport)), B(Languages.Supports(L, Languages.ReportedLsupport)),
            L.AdaptivePerson, L.InstanceName);
    }

    private void Run()
    {
        OUT = f.StdOut;
        var literate = new LiterateModule(f);
        var syntaxNonterminals = new SyntaxNonterminals();
        var htmlNonterminals = new HtmlNonterminals();
        var supervisorNonterminals = new SupervisorNonterminals();
        words = new WordsModule(f, syntaxNonterminals.Register, htmlNonterminals.Register,
            supervisorNonterminals.Register);
        var syntax = new SyntaxModule(words, syntaxNonterminals, InbuildTool.InbuildTool.SyntaxSetup);
        var html = new HtmlModule(f, words, htmlNonterminals);
        var arch = new ArchModule(f);
        s = new SupervisorModule(f, words, syntax, html, arch, supervisorNonterminals, literate);
        f.DebugLog = OUT;
        Streams.EnableDebugging(OUT);
        Supervisor.AddNest(s, Pathnames.FromText(T("inform7/Internal")), Nests.InternalNestTag);
        Supervisor.AddNest(s, Pathnames.FromText(T("nest")), Nests.GenericNestTag);
        f.SetPathToLPResources(Pathnames.FromText(T("inform7/Internal")));
        Supervisor.SetI7Bundle(s, Pathnames.FromText(T("projects/Kitted.inform")));
        Supervisor.OptioneeringComplete(s, null, false, ProbeLoadPreform);
        Supervisor.GoOperational(s);
        var proj = Supervisor.ProjectSetAtCommandLine(s)!;
        f.WriteTo(OUT, "== graphing\n");
        var V = Copies.BuildingSoon(proj.AsCopy);
        Graphs.Describe(s, OUT, V, true);

        f.WriteTo(OUT, "== project\n");
        var pv = Projects.GetVersion(proj);
        f.WriteTo(OUT, "project %S by %S: stand-alone %d, path %p, build %p, materials %p, output %f, " +
            "releasing %d, version %v, Main %d, index %S\n",
            proj.AsCopy.Edition.Work.Title, proj.AsCopy.Edition.Work.AuthorName,
            B(Projects.StandAlone(proj)), Projects.Path(proj), Projects.BuildPath(proj),
            Projects.MaterialsPath(proj), Projects.GetPrimaryOutput(proj),
            B(Projects.CurrentlyReleasing(proj)), pv, B(Projects.MainDefined(proj)),
            Projects.IndexStructure(proj));
        foreach (var kd in proj.KitsToInclude)
            f.WriteTo(OUT, "uses %S because of kit %S, language %S\n",
                kd.Kit.AsCopy.Edition.Work.Title, kd.BecauseOfKit?.AsCopy.Edition.Work.Title,
                kd.BecauseOfLanguage?.AsCopy.Edition.Work.Title);
        foreach (var kc in Projects.ListOfKitConfigurations(proj))
            f.WriteTo(OUT, "config %S`%S flag %d\n", kc.Owner.AsCopy.Edition.Work.Title, kc.SymbolName, B(kc.IsFlag));
        f.WriteTo(OUT, "linked tinykit %d, nope %d; uses TinyKit %d, tinykit %d\n",
            B(Projects.GetLinkedKit(proj, T("tinykit")) is not null),
            B(Projects.GetLinkedKit(proj, T("nope")) is not null),
            B(Projects.UsesKit(proj, T("TinyKit"))), B(Projects.UsesKit(proj, T("tinykit"))));
        f.WriteTo(OUT, "early source text:\n");
        Projects.EarlySourceText(OUT, proj);
        foreach (var P in Kits.InterPaths(Projects.NestList(proj)))
            f.WriteTo(OUT, "inter path %p\n", P);
        foreach (var S in Projects.Source(proj)!)
            f.WriteTo(OUT, "source %f (%S) draws %d\n", S.AsFile, S.SourceSource,
                B(Projects.DrawsFromSourceFile(proj, S.AsSourceFile)));
        f.WriteTo(OUT, "materialise: %p %p %p\n",
            Projects.MaterialisePathname(s, Pathnames.FromText(T("a/b")), T("Story.inform")),
            Projects.MaterialisePathname(s, null, T("story.ni.txt")),
            Projects.MaterialisePathname(s, null, T("nodot")));
        Copies.ListAttachedErrors(OUT, proj.AsCopy);
        Copies.ListAttachedWarnings(OUT, proj.AsCopy);

        f.WriteTo(OUT, "== kits\n");
        foreach (var kd in proj.KitsToInclude) ShowKit(kd.Kit);

        f.WriteTo(OUT, "== extensions\n");
        InformExtension? prev = null;
        foreach (var E in proj.ExtensionsIncluded)
        {
            ShowExtension(proj, E);
            if (prev is not null)
                f.WriteTo(OUT, "  cmp previous: edition %d, author %d, title %d, length %d\n",
                    Sign(Extensions.CompareByEdition(E, prev)), Sign(Extensions.CompareByAuthor(E, prev)),
                    Sign(Extensions.CompareByTitle(E, prev)), Sign(Extensions.CompareByLength(E, prev)));
            prev = E;
        }
        f.WriteTo(OUT, "all extensions:");
        foreach (var E in f.Memory.LoopOver<InformExtension>()) { f.WriteTo(OUT, " "); Extensions.Write(f, OUT, E); }
        f.WriteTo(OUT, "\n");

        f.WriteTo(OUT, "== languages\n");
        ShowLanguage("play", Projects.GetLanguageOfPlay(proj));
        ShowLanguage("syntax", Projects.GetLanguageOfSyntax(proj));
        ShowLanguage("index", Projects.GetLanguageOfIndex(proj));
        var search = Projects.NestList(proj);
        ShowLanguage("find English language", Languages.FindFor(s, T("English language"), search));
        ShowLanguage("find English by Graham Nelson", Languages.FindFor(s, T("English by Graham Nelson"), search));
        ShowLanguage("find Klingon", Languages.FindFor(s, T("Klingon"), search));
        ShowLanguage("find Ruritanian", Languages.FindFor(s, T("Ruritanian Language"), search));
        ShowLanguage("find Martian", Languages.FindFor(s, T("Martian"), search));
        f.WriteTo(OUT, "cue 'in English' %S; 'IN TLHINGAN HOL' %S; 'nope' %S\n",
            Languages.FindByNativeCue(s, T("in English"), search),
            Languages.FindByNativeCue(s, T("IN TLHINGAN HOL"), search),
            Languages.FindByNativeCue(s, T("nope"), search));
        f.WriteTo(OUT, "all languages:");
        foreach (var L in f.Memory.LoopOver<InformLanguage>()) f.WriteTo(OUT, " %J", L);
        f.WriteTo(OUT, "\n");

        f.WriteTo(OUT, "== census\n");
        foreach (var R in Projects.PerformCensus(proj))
        {
            f.WriteTo(OUT, "census: ");
            Copies.WriteCopy(OUT, R.Copy);
            f.WriteTo(OUT, " in %p\n", Nests.GetLocation(R.Nest));
        }

        f.WriteTo(OUT, "== features\n");
        arch.Features.List(OUT, true, null);
        f.WriteTo(OUT, "\n");
        arch.Features.List(OUT, false, null);
        f.WriteTo(OUT, "\n");
    }
}
