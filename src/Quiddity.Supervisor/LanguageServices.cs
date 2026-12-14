// Ported from Inform 7, inbuild/supervisor-module: Chapter 5/Language Services.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Supervisor;

/// <summary>
/// The metadata for a natural language, which comes from a small resource folder called
/// its bundle (upstream's <c>inform_language</c>). Created through the object registry,
/// since <c>&lt;natural-language&gt;</c> looks through all of them in creation order.
/// </summary>
public sealed class InformLanguage : Allocated
{
    public InbuildCopy AsCopy { get; internal set; } = null!;

    /// <summary>The instance name, e.g., "German language".</summary>
    public Wording InstanceName { get; internal set; }

    /// <summary>The instance, e.g., "German language", which the core module makes.</summary>
    public object? NlInstance { get; set; }

    /// <summary>The ISO 639-1 code, e.g., "fr" or "de".</summary>
    public TextStream? IsoCode { get; internal set; }

    /// <summary>The name in the language itself, e.g., "Deutsch".</summary>
    public TextStream? TranslatedName { get; internal set; }

    /// <summary>E.g., "in deutscher Sprache".</summary>
    public TextStream? NativeCue { get; internal set; }

    /// <summary>The extension this language belongs to, if it does.</summary>
    public InformExtension? BelongsTo { get; internal set; }

    /// <summary>Which person text substitutions are written from, or -1 if none is specified yet.</summary>
    public int AdaptivePerson { get; set; }

    /// <summary>Whether a Preform syntax definition has been read for this.</summary>
    public bool PreformLoaded { get; internal set; }

    public bool[] Supports { get; } = new bool[Languages.MaxLsupports];
}

public sealed partial class SupervisorModule
{
    /// <summary>The search list for the words module's Preform callback (upstream's <c>search_list_for_Preform_callback</c>).</summary>
    internal List<InbuildNest>? SearchListForPreformCallback;

    /// <summary>
    /// Hook for the core module: the default language, used when writing the ISO code
    /// of no particular language (upstream's <c>DefaultLanguage::get(NULL)</c>, under
    /// <c>#ifdef CORE_MODULE</c>). Without it, no default is supplied.
    /// </summary>
    public Func<InformLanguage?>? DefaultLanguage { get; set; }
}

/// <summary>Behaviour specific to copies of the language genre (upstream's <c>Languages::</c>).</summary>
public static class Languages
{
    public const int PlayedLsupport = 1;
    public const int WrittenLsupport = 2;
    public const int IndexedLsupport = 3;
    public const int ReportedLsupport = 4;
    public const int MaxLsupports = 5;

    /// <summary>Called as soon as a new copy of the language genre is created.</summary>
    public static void Scan(InbuildCopy? C)
    {
        if (C is null) InternalErrorException.Raise("no copy to scan", "inbuild/supervisor-module/Chapter 5/Language Services.w", 38);
        var s = C!.Supervisor;
        var f = s.Foundation;
        var L = f.Memory.Create<InformLanguage>();
        L.AsCopy = C;
        Copies.SetMetadata(C, L);
        var sentenceFormat = Str.New();
        f.WriteTo(sentenceFormat, "%S language", C.Edition.Work.Title);
        L.InstanceName = s.Words.Feeds.FeedText(sentenceFormat);
        L.NlInstance = null;
        L.PreformLoaded = false;
        L.AdaptivePerson = -1; // i.e., none yet specified
        // these defaults should always be overwritten
        L.IsoCode = Str.Literal("en");
        L.TranslatedName = Str.Literal("English");
        // but not this one
        L.NativeCue = null;
        L.BelongsTo = null;
        for (var i = 0; i < MaxLsupports; i++) L.Supports[i] = false;

        var aboutFile = Filenames.In(PathToBundle(L), Str.Literal("about.txt"));
        if (TextFiles.Exists(s.Foundation, aboutFile))
            MetadataError(C, "a language bundle should no longer use an 'about.txt' file");

        var F = Filenames.In(C.LocationIfPath, Str.Literal("language_metadata.json"));
        if (TextFiles.Exists(s.Foundation, F))
        {
            JsonMetadata.ReadMetadataFile(C, F, null, null);
            if (C.MetadataRecord is not null)
            {
                var languageDetails = Json.LookUpObject(C.MetadataRecord, Str.Literal("language-details"));
                if (languageDetails is not null)
                    ExtractTheLanguageDetails(L, languageDetails);
                else
                    MetadataError(C, "'language_metadata.json' must contain a \"language-details\" field");
                var needs = Json.LookUpObject(C.MetadataRecord, Str.Literal("needs"));
                if (needs is not null)
                    MetadataError(C, "language bundle is not allowed to have 'needs'");
            }
        }
        else
        {
            s.Explain(2, "(no JSON metadata file found at %f)\n", F);
            MetadataError(C, "a language bundle must now provide a 'language_metadata.json' file");
        }
    }

    private static void MetadataError(InbuildCopy C, string text)
    {
        var err = Str.New();
        C.Supervisor.Foundation.WriteTo(err, "%s", text);
        Copies.AttachError(C.Supervisor, C, CopyErrors.NewT(CopyErrors.MetadataMalformedCe, -1, err));
    }

    private static void ExtractTheLanguageDetails(InformLanguage L, JsonValue languageDetails)
    {
        var translatedName = Json.LookUpObject(languageDetails, Str.Literal("translated-name"));
        if (translatedName is not null) L.TranslatedName = Str.Duplicate(translatedName.IfString);

        var isoCode = Json.LookUpObject(languageDetails, Str.Literal("iso-639-1-code"));
        if (isoCode is not null) L.IsoCode = Str.Duplicate(isoCode.IfString);

        var translatedSyntaxCue = Json.LookUpObject(languageDetails, Str.Literal("translated-syntax-cue"));
        if (translatedSyntaxCue is not null) L.NativeCue = Str.Duplicate(translatedSyntaxCue.IfString);

        var supports = Json.LookUpObject(languageDetails, Str.Literal("supports"));
        if (supports is not null)
        {
            foreach (var E in supports.IfList!)
            {
                var key = E.IfString;
                if (Str.EqWideString(key, "played")) L.Supports[PlayedLsupport] = true;
                if (Str.EqWideString(key, "written")) L.Supports[WrittenLsupport] = true;
                if (Str.EqWideString(key, "indexed")) L.Supports[IndexedLsupport] = true;
                if (Str.EqWideString(key, "reported")) L.Supports[ReportedLsupport] = true;
            }
        }
    }

    public static Pathname? PathToBundle(InformLanguage L) => L.AsCopy.LocationIfPath;

    /// <summary>The <c>%J</c> escape, which, as upstream's, writes to the debugging log whatever the stream.</summary>
    public static void Log(SupervisorModule s, TextStream? OUT, object? vL)
    {
        var L = vL as InformLanguage;
        if (L is null) s.Foundation.Log("<null-language>");
        else s.Foundation.Log("%S", L.AsCopy.Edition.Work.Title);
    }

    /// <summary>Writes the ISO code of a language, for the bibliographic data of a story.</summary>
    public static void WriteIsoCode(SupervisorModule s, TextStream? OUT, InformLanguage? L)
    {
        if (L is null && s.DefaultLanguage is not null) L = s.DefaultLanguage();
        s.Foundation.WriteTo(OUT, "%S", L!.IsoCode);
    }

    /// <summary>Whether a language supports a given level of translation.</summary>
    public static bool Supports(InformLanguage? L, int S)
    {
        if (S < 1 || S >= MaxLsupports) InternalErrorException.Raise("support out of range", "inbuild/supervisor-module/Chapter 5/Language Services.w", 147);
        if (L is null) return false;
        return L.Supports[S];
    }

    // ------------------------------------------------------------------------
    // Graph

    /// <summary>
    /// The project depends on <c>FrenchLanguageKit</c>, say, for the language of play
    /// French. (That kit should now be included in the French Language extension.)
    /// </summary>
    public static void AddKitDependenciesToProject(InformLanguage L, InformProject project)
    {
        var kitname = Str.New();
        L.AsCopy.Supervisor.Foundation.WriteTo(kitname, "%SLanguageKit", L.AsCopy.Edition.Work.Title);
        Projects.AddKitDependency(project, kitname, L, null, null, null);
    }

    public static void ConstructGraph(InformLanguage? L)
    {
        if (L is not null && L.BelongsTo is not null)
            Graphs.NeedThisToUse(L.AsCopy.Vertex, L.BelongsTo.AsCopy.Vertex);
    }

    // ------------------------------------------------------------------------
    // Finding by name

    /// <summary>Reads the Preform grammar for a language, if that has not yet been done.</summary>
    public static bool ReadPreformDefinition(InformLanguage? L, List<InbuildNest>? S)
    {
        if (L is null) InternalErrorException.Raise("no language", "inbuild/supervisor-module/Chapter 5/Language Services.w", 184);
        if (!L!.PreformLoaded)
        {
            var s = L.AsCopy.Supervisor;
            L.PreformLoaded = true;
            s.SearchListForPreformCallback = S;
            var n = s.SharedPreformCallback!(L);
            if (!n) return false;
        }
        return true;
    }

    /// <summary>
    /// Upstream's <c>PREFORM_LANGUAGE_FROM_NAME_WORDS_CALLBACK</c>, which the words module
    /// calls when reading Preform grammar.
    /// </summary>
    public static InformLanguage? PreformFind(SupervisorModule s, TextStream? name) =>
        FindFor(s, name, s.SearchListForPreformCallback!);

    /// <summary>Finds the language with a given name, e.g., "German", looking in the given nests.</summary>
    public static InformLanguage? FindFor(SupervisorModule s, TextStream? name, List<InbuildNest> search)
    {
        var f = s.Foundation;
        TextStream? author = null;
        var mr = new MatchResults();
        if (Regexp.Match(mr, name, "(%c+) [Ll]anguage by (%c+)"))
        {
            name = Str.Duplicate(mr.Exp[0]); author = Str.Duplicate(mr.Exp[1]);
        }
        else if (Regexp.Match(mr, name, "(%c+) by (%c+)"))
        {
            name = Str.Duplicate(mr.Exp[0]); author = Str.Duplicate(mr.Exp[1]);
        }
        else if (Regexp.Match(mr, name, "(%c+) [Ll]anguage"))
        {
            name = Str.Duplicate(mr.Exp[0]);
        }
        var title = Str.New();
        f.WriteTo(title, "%S Language", name);
        var extensionReq = Requirements.AnyVersionOf(Works.New(s.ExtensionBundleGenre, title, author));
        var extensionR = Nests.SearchForBest(s, extensionReq, search);
        if (extensionR is not null)
        {
            var E = Extensions.FromCopy(extensionR.Copy);
            var N = Extensions.MaterialsNest(E!);
            if (N is not null)
            {
                var longer = new List<InbuildNest> { N };
                var req = Requirements.AnyVersionOf(Works.New(s.LanguageGenre, name, Str.Literal("")));
                var R = Nests.SearchForBest(s, req, longer);
                if (R is not null)
                {
                    var L = LanguageManager.FromCopy(R.Copy)!;
                    L.BelongsTo = E;
                    return L;
                }
            }
        }
        var req2 = Requirements.AnyVersionOf(Works.New(s.LanguageGenre, name, Str.Literal("")));
        var R2 = Nests.SearchForBest(s, req2, search);
        if (R2 is not null) return LanguageManager.FromCopy(R2.Copy);
        return null;
    }

    /// <summary>
    /// Converts a native cue, such as <c>en français</c>, to the name of a language, such
    /// as <c>French</c>. This does not work for language bundles inside extensions, and is
    /// deprecated.
    /// </summary>
    public static TextStream? FindByNativeCue(SupervisorModule s, TextStream? cue, List<InbuildNest> search)
    {
        s.Explain(3, "(find language by native cue %S)\n", cue);
        var results = new List<InbuildSearchResult>();
        Nests.SearchFor(s, Requirements.AnythingOfGenre(s.LanguageGenre), search, results);
        foreach (var searchResult in results)
        {
            var L = LanguageManager.FromCopy(searchResult.Copy)!;
            if (Str.EqInsensitive(cue, L.NativeCue))
            {
                s.Explain(3, "(found at %p)\n", L.AsCopy.LocationIfPath);
                return L.AsCopy.Edition.Work.Title;
            }
        }
        s.Explain(3, "(not found)\n");
        return null;
    }
}

public sealed partial class SupervisorNonterminals
{
    /// <summary>
    /// <c>&lt;natural-language&gt;</c>: the English-language name of a language already
    /// loaded, such as "French". Unlike <see cref="Languages.FindFor"/>, it does not scan
    /// nests for more.
    /// </summary>
    private int NaturalLanguageM(Wording w, ref int x, ref object? xp)
    {
        var s = Supervisor!;
        foreach (var L in s.Foundation.Memory.LoopOver<InformLanguage>())
            if (s.Words.Wordings.Match(w, Wordings.FirstWord(L.InstanceName)))
            {
                xp = L;
                return 1;
            }
        // Upstream's "==> { fail }" returns FAIL_NONTERMINAL, which is not zero, so a
        // direct parse of this nonterminal succeeds with no language when none matches.
        return Preform.FailNonterminal;
    }
}
