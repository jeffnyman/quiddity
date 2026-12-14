// Ported from Inform 7, inbuild/supervisor-module: Chapter 7/Extensions Index Page.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Supervisor;

/// <summary>An entry in the key to the symbols on the extensions page (upstream's <c>extensions_key_item</c>).</summary>
public sealed class ExtensionsKeyItem
{
    public TextStream ImageUrl = null!;
    public TextStream Gloss = null!;
    public bool Displayed;
    public TextStream Ideograph = null!;
}

/// <summary>
/// Upstream's <c>ExtensionIndex::</c>: the index page of the extension mini-website,
/// shown in the Extensions tab of the Inform apps.
/// </summary>
public static class ExtensionIndex
{
    public const string ProblemSymbol = "border=\"0\" height=\"12\" src=\"inform:/doc_images/census_problem.png\"";
    public const string RevealSymbol = "border=\"0\" src=\"inform:/doc_images/Reveal.png\"";
    public const string HelpSymbol = "border=\"0\" src=\"inform:/doc_images/help.png\"";
    public const string PasteSymbol = "paste";
    public const string InstallSymbol = "install";
    public const string UninstallSymbol = "uninstall";
    public const string ModerniseSymbol = "modernise";
    public const string BuiltInSymbol = "border=\"0\" src=\"inform:/doc_images/builtin_ext.png\"";
    public const string ProjectSpecificSymbol = "border=\"0\" src=\"inform:/doc_images/folder4.png\"";
    public const string LegacyAreaSymbol = "border=\"0\" src=\"inform:/doc_images/pspec_ext.png\"";

    public const int SortCeByTitle = 1;
    public const int SortCeByAuthor = 2;
    public const int SortCeByLocation = 3;
    public const int SortCeByUsage = 4;

    public static void Write(InformProject? proj)
    {
        if (proj is null) InternalErrorException.Raise("no project", "inbuild/supervisor-module/Chapter 7/Extensions Index Page.w", 11);
        var s = proj!.AsCopy.Supervisor;
        var f = s.Foundation;
        var F = ExtensionWebsite.CutWayForIndexPage(proj);
        if (F is null) return;

        var L = new List<InbuildSearchResult>();
        var U = new List<InbuildCopy>();
        var R = new List<InbuildRequirement>();
        int internalsUsed = 0, materialsUsed = 0, externalsUsed = 0;
        int internalsInstalled = 0, materialsInstalled = 0;

        // See what we have installed and used:
        var searchList = new List<InbuildNest>();
        var materials = Projects.MaterialsNest(proj);
        if (materials is not null) searchList.Add(materials);
        var @internal = Supervisor.Internal(s);
        if (@internal is not null) searchList.Add(@internal);
        var req = Requirements.AnythingOfGenre(s.ExtensionBundleGenre);
        if (searchList.Count > 0) Nests.SearchFor(s, req, searchList, L);
        FindUsedExtensions(proj, U, R);
        foreach (var res in L)
        {
            if (Nests.GetTag(res.Nest) == Nests.InternalNestTag) internalsInstalled++;
            else if (Nests.GetTag(res.Nest) == Nests.MaterialsNestTag) materialsInstalled++;
        }
        foreach (var C in U)
            if (C.NestOfOrigin is not null)
            {
                switch (Nests.GetTag(C.NestOfOrigin))
                {
                    case Nests.InternalNestTag: internalsUsed++; break;
                    case Nests.MaterialsNestTag: materialsUsed++; break;
                    default: externalsUsed++; Nests.AddSearchResult(L, C.NestOfOrigin, C, req); break;
                }
            }

        var OUT = Streams.OpenToFile(s.Foundation, F!, TextEncoding.Utf8);
        if (OUT is null) return;
        s.Html.InformPages.Header(OUT, Str.Literal("Extensions"), InstalledFiles.JavascriptForOneExtensionIres, null);

        // Write the body of the HTML:
        ExtensionWebsite.AddHomeBreadcrumb(s, Str.Literal("Extensions in this Project"));
        ExtensionWebsite.TitlingAndNavigation(s, OUT, Str.Literal("Those installed and those used"));
        f.Html.BeginHtmlTable(OUT, null, true, 0, 4, 0, 0, 0);
        f.Html.FirstHtmlColumn(OUT, 0);
        f.Html.TagWith(OUT, "img", "src='inform:/doc_images/extensions@2x.png' border=0 width=150 height=150");
        f.Html.NextHtmlColumn(OUT, 0);
        DisplayLocationOfInstalledExtensions(OUT, proj, materialsInstalled, materialsUsed, internalsInstalled,
            internalsUsed, externalsUsed);
        f.Html.EndHtmlRow(OUT);
        f.Html.EndHtmlTable(OUT);
        f.Html.Tag(OUT, "hr");
        f.Html.OpenTag(OUT, "p");
        f.Html.OpenTag(OUT, "b");
        f.WriteTo(OUT, "The project '%S' currently uses...", proj.AsCopy.Edition.Work.Title);
        f.Html.Close(OUT, "b");
        f.Html.Close(OUT, "p");
        var usageState = true;
        DisplayAlphabetisedDirectory(OUT, proj, L, U, usageState);
        f.Html.Tag(OUT, "hr");
        if (internalsUsed < internalsInstalled || materialsUsed < materialsInstalled)
        {
            f.Html.OpenTag(OUT, "p");
            f.Html.OpenTag(OUT, "b");
            f.WriteTo(OUT, "These are available, but are not used by '%S'...", proj.AsCopy.Edition.Work.Title);
            f.Html.Close(OUT, "b");
            f.Html.Close(OUT, "p");
            usageState = false;
            DisplayAlphabetisedDirectory(OUT, proj, L, U, usageState);
        }

        s.Html.InformPages.Footer(OUT);
        Streams.Close(OUT);
    }

    private static void DisplayLocationOfInstalledExtensions(TextStream OUT, InformProject proj,
        int materialsInstalled, int materialsUsed, int internalsInstalled, int internalsUsed, int externalsUsed)
    {
        var s = proj.AsCopy.Supervisor;
        var f = s.Foundation;
        f.Html.OpenTag(OUT, "p");
        var P = Nests.GetLocation(Projects.MaterialsNest(proj));
        P = Pathnames.Down(P, Str.Literal("Extensions"));
        s.Html.PasteButtons.OpenFile(OUT, P, null, ProjectSpecificSymbol);
        f.WriteTo(OUT, "&nbsp;");
        if (materialsInstalled > 0)
        {
            f.WriteTo(OUT, "%d extension%s installed in the .materials folder for the project '%S'",
                materialsInstalled, materialsInstalled == 1 ? " is" : "s are", proj.AsCopy.Edition.Work.Title);
            SayHowManyAreUsed(f, OUT, materialsInstalled, materialsUsed);
            f.WriteTo(OUT, " (Click the icon to show the location.)");
        }
        else
        {
            f.WriteTo(OUT, "No extensions are installed in the .materials folder for the " +
                "project '%S'. (Click the icon to show the location. " +
                "Extensions should be put in the 'Extensions' subfolder of this: you " +
                "can put them there yourself, or use the Inform app to install them " +
                "for you.)", proj.AsCopy.Edition.Work.Title);
        }
        f.Html.Close(OUT, "p");

        f.Html.OpenTag(OUT, "p");
        f.Html.TagWith(OUT, "img", BuiltInSymbol);
        f.WriteTo(OUT, "&nbsp;");
        f.WriteTo(OUT, "The Inform app comes with a small number of built-in extensions, which " +
            "you need not install, and which are automatically included if necessary. " +
            "'%S' has access to %d", proj.AsCopy.Edition.Work.Title, internalsInstalled);
        SayHowManyAreUsed(f, OUT, internalsInstalled, internalsUsed);
        f.Html.Close(OUT, "p");

        if (externalsUsed > 0)
        {
            f.Html.OpenTag(OUT, "p");
            f.Html.TagWith(OUT, "img", LegacyAreaSymbol);
            f.WriteTo(OUT, "&nbsp;");
            f.WriteTo(OUT, "And '%S' still uses %d extension%s from the legacy extensions area. Best " +
                "practice is to install %s into .materials instead, which the Inform app " +
                "can do for you.",
                proj.AsCopy.Edition.Work.Title, externalsUsed, externalsUsed == 1 ? "" : "s",
                externalsUsed == 1 ? "it" : "them");
            f.Html.Close(OUT, "p");
        }
    }

    private static void SayHowManyAreUsed(FoundationModule f, TextStream OUT, int i, int u)
    {
        if (u == 0)
        {
            if (i == 1) f.WriteTo(OUT, ", but it doesn't use it.");
            else if (i == 2) f.WriteTo(OUT, ", but it doesn't use either of them.");
            else f.WriteTo(OUT, ", but it doesn't use any of them.");
        }
        else if (u < i) f.WriteTo(OUT, ", but it uses only %d.", u);
        else if (u == 1) f.WriteTo(OUT, ", and it uses it.");
        else if (u == 2) f.WriteTo(OUT, ", and it uses both of them.");
        else f.WriteTo(OUT, ", and it uses all of them.");
    }

    /// <summary>
    /// An alphabetised directory of extensions, with useful information about them, and
    /// then a list of any oddities found.
    /// </summary>
    private static void DisplayAlphabetisedDirectory(TextStream OUT, InformProject proj,
        List<InbuildSearchResult> L, List<InbuildCopy> U, bool usageState)
    {
        var s = proj.AsCopy.Supervisor;
        var f = s.Foundation;
        var keyList = new List<ExtensionsKeyItem>();
        var d = 3;

        // Sort the census into the appropriate order:
        var selected = new List<InbuildSearchResult>();
        foreach (var res in L)
        {
            var found = false;
            foreach (var C in U)
                if (C == res.Copy)
                {
                    found = true;
                    break;
                }
            if (found == usageState) selected.Add(res);
        }
        var sortedCensusResults = selected.ToArray();
        var noEntriesInSet = sortedCensusResults.Length;
        Comparison<InbuildSearchResult> criterion = d switch
        {
            SortCeByTitle => CompareResByTitle,
            SortCeByAuthor => CompareResByAuthor,
            SortCeByLocation => CompareResByLocation,
            SortCeByUsage => CompareResByTitle,
            _ => InternalErrorException.Raise<Comparison<InbuildSearchResult>>("no such sorting criterion"),
        };
        QSort.Sort(sortedCensusResults, criterion);

        // Display the sorted version of the census:
        f.Html.BeginHtmlTable(OUT, Str.Literal("stripeone"), true, 0, 0, 2, 0, 0);
        switch (d)
        {
            case SortCeByTitle:
            case SortCeByUsage:
                BeginTintedCensusLine(f, OUT);
                f.WriteTo(OUT, "Extensions in alphabetical order");
                EndTintedCensusLine(f, OUT);
                break;
            case SortCeByLocation:
                BeginTintedCensusLine(f, OUT);
                f.WriteTo(OUT, "Extensions grouped by location");
                EndTintedCensusLine(f, OUT);
                break;
        }
        var stripe = 0;
        var currentAuthorName = Str.New();
        for (var i = 0; i < noEntriesInSet; i++)
        {
            var res = sortedCensusResults[i];
            if (d == SortCeByAuthor && Str.Ne(currentAuthorName, res.Copy.Edition.Work.AuthorName))
            {
                Str.Copy(currentAuthorName, res.Copy.Edition.Work.AuthorName);
                BeginTintedCensusLine(f, OUT);
                f.WriteTo(OUT, "%S", res.Copy.Edition.Work.RawAuthorName);
                EndTintedCensusLine(f, OUT);
                stripe = 0;
            }
            stripe = 1 - stripe;
            if (stripe == 0) f.Html.FirstHtmlColumnColoured(OUT, 0, Str.Literal("stripetwo"), 0);
            else f.Html.FirstHtmlColumnColoured(OUT, 0, Str.Literal("stripeone"), 0);
            PrintCensusLine(OUT, proj, res, keyList, d, usageState);
            f.Html.EndHtmlRow(OUT);
            if (stripe == 0) FirstHtmlColumnWrapping(f, OUT, 0, Str.Literal("stripetwo"), 4, 48, 4);
            else FirstHtmlColumnWrapping(f, OUT, 0, Str.Literal("stripeone"), 4, 48, 4);
            PrintRubricLine(OUT, s, res);
            f.Html.EndHtmlRow(OUT);
        }
        BeginTintedCensusLine(f, OUT);
        f.Html.BeginSpan(OUT, Str.Literal("smaller"));
        f.WriteTo(OUT, "%d extension%s in total", noEntriesInSet, noEntriesInSet == 1 ? "" : "s");
        f.Html.EndSpan(OUT);
        EndTintedCensusLine(f, OUT);
        f.Html.EndHtmlTable(OUT);

        // Print the key to any symbols used in the census lines:
        if (keyList.Count > 0) RenderKey(s, OUT, keyList);

        // Transcribe any census errors, which are the copy errors on the copies found:
        var noCensusErrors = 0;
        for (var i = 0; i < noEntriesInSet; i++)
            noCensusErrors += sortedCensusResults[i].Copy.ErrorsReadingSourceText.Count;
        if (noCensusErrors > 0)
        {
            // Include the headnote explaining what census errors are:
            f.Html.Tag(OUT, "hr");
            f.Html.OpenTag(OUT, "p");
            f.Html.TagWith(OUT, "img", "border=0 align=\"left\" src=inform:/doc_images/census_problem.png");
            f.WriteTo(OUT, "<b>Warning</b>. Inform checks the folder of user-installed extensions " +
                "each time it translates the source text, in order to keep this directory " +
                "page up to date. Each file must be a properly labelled extension (with " +
                "its titling line correctly identifying itself), and must be in the right " +
                "place - e.g. 'Marbles by Daphne Quilt' must have the filename 'Marbles.i7x' " +
                "(or just 'Marbles' with no file extension) and be stored in the folder " +
                "'Daphne Quilt'. The title should be at most %d characters long; the " +
                "author name, %d. At the last check, these rules were not being followed:",
                ExtensionServices.MaxExtensionTitleLength, ExtensionServices.MaxExtensionAuthorLength);
            f.Html.Close(OUT, "p");
            for (var i = 0; i < noEntriesInSet; i++)
            {
                var res = sortedCensusResults[i];
                foreach (var CE in res.Copy.ErrorsReadingSourceText)
                {
                    if (s.IndexModulePresent) f.Html.OpenIndentedP(OUT, 2, "hanging");
                    else f.Html.OpenTag(OUT, "p");
                    f.WriteTo(OUT, "<b>%X</b> - ", res.Copy.Edition.Work);
                    CopyErrors.Write(f, OUT, CE);
                    f.Html.Close(OUT, "p");
                }
            }
        }
    }

    /// <summary>Usually white text on a grey background.</summary>
    private static void BeginTintedCensusLine(FoundationModule f, TextStream OUT)
    {
        f.Html.FirstHtmlColumnColoured(OUT, 0, Str.Literal("tintedrow"), 4);
        f.Html.BeginSpan(OUT, Str.Literal("extensioncensusentry"));
        f.WriteTo(OUT, "&nbsp;");
    }

    private static void EndTintedCensusLine(FoundationModule f, TextStream OUT)
    {
        f.Html.EndSpan(OUT);
        f.Html.EndHtmlRow(OUT);
    }

    private static void PrintCensusLine(TextStream OUT, InformProject proj, InbuildSearchResult res,
        List<ExtensionsKeyItem> keyList, int d, bool usageState)
    {
        var s = proj.AsCopy.Supervisor;
        var f = s.Foundation;

        // Column 1:
        var E = Extensions.FromCopy(res.Copy);
        f.Html.BeginSpan(OUT, Str.Literal("extensionindexentry"));
        if (res.Copy.ErrorsReadingSourceText.Count == 0)
        {
            var sl = Extensions.TopLineLocation(E!);
            if (sl.FileOfOrigin is not null)
            {
                AddToKey(s, keyList, RevealSymbol, Str.Literal("See source text"));
                s.Html.SourceLinks.Link(OUT, sl, false);
                f.WriteTo(OUT, " ");
            }
        }
        var link = Str.New();
        var URL = Str.New();
        var F = ExtensionWebsite.PageFilename(proj, res.Copy.Edition, -1);
        if (TextFiles.Exists(s.Foundation, F!))
        {
            f.WriteTo(URL, "%f", ExtensionWebsite.PageFilenameRelativeToMaterials(res.Copy.Edition, -1));
            f.WriteTo(link, "href='inform:/");
            Works.EscapeApostrophes(f, link, URL);
            f.WriteTo(link, "' style=\"text-decoration: none\"");
        }
        if (Str.Len(link) > 0) f.Html.OpenWith(OUT, "a", "%S class=\"registrycontentslink\"", link);
        if (d != SortCeByAuthor)
        {
            f.WriteTo(OUT, "%S", res.Copy.Edition.Work.RawTitle);
            if (Nests.GetTag(res.Nest) != Nests.InternalNestTag)
                f.WriteTo(OUT, " by %S", res.Copy.Edition.Work.RawAuthorName);
        }
        else
        {
            f.WriteTo(OUT, "%S", res.Copy.Edition.Work.RawTitle);
        }
        if (Str.Len(link) > 0) f.Html.Close(OUT, "a");
        f.Html.EndSpan(OUT);
        if (Str.Len(link) > 0)
        {
            f.WriteTo(OUT, " ");
            f.Html.OpenWith(OUT, "a", "%S", link);
            f.Html.TagWith(OUT, "img", "%s", HelpSymbol);
            AddToKey(s, keyList, HelpSymbol, Str.Literal("Documentation (click to read)"));
            f.Html.Close(OUT, "a");
        }
        var at = Extensions.GetInclusionSentence(E);
        if (at is not null)
        {
            var W = Node.GetText(at);
            var sl = s.Words.Lexer.WordLocation(Wordings.FirstWn(W));
            if (sl.FileOfOrigin is not null)
            {
                f.WriteTo(OUT, " ");
                f.Html.OpenTag(OUT, "em");
                f.WriteTo(OUT, "&mdash; included here: ");
                f.Html.Close(OUT, "em");
                f.WriteTo(OUT, " ");
                s.Html.SourceLinks.Link(OUT, sl, true);
                AddToKey(s, keyList, RevealSymbol,
                    Str.Literal("Open source (left of title: the whole extension; right: where it is Included"));
            }
        }
        if (res.Copy.ErrorsReadingSourceText.Count > 0)
        {
            f.WriteTo(OUT, " ");
            f.Html.TagWith(OUT, "img", "%s", ProblemSymbol);
            AddToKey(s, keyList, ProblemSymbol, Str.Literal("Has errors (see below)"));
        }
        else
        {
            if (!usageState)
            {
                f.WriteTo(OUT, " ");
                var inclusionText = Str.New();
                f.WriteTo(inclusionText, "Include %X.\n\n\n", res.Copy.Edition.Work);
                s.Html.PasteButtons.PasteTextNewStyle(OUT, inclusionText);
                AddToKey(s, keyList, PasteSymbol, Str.Literal("Source text to Include this (click to paste in)"));
                if (Nests.GetTag(res.Nest) == Nests.MaterialsNestTag)
                {
                    f.WriteTo(OUT, " ");
                    ExtensionInstaller.UninstallButton(OUT, proj, res.Copy);
                    AddToKey(s, keyList, UninstallSymbol, Str.Literal("Remove from this project"));
                    f.WriteTo(OUT, "&nbsp;");
                }
            }
            else
            {
                if (Nests.GetTag(res.Nest) == Nests.ExternalNestTag)
                {
                    f.WriteTo(OUT, " ");
                    ExtensionInstaller.InstallButton(OUT, proj, res.Copy);
                    f.WriteTo(OUT, "&nbsp;");
                    AddToKey(s, keyList, InstallSymbol, Str.Literal("Install to this project"));
                }
            }
            if (res.Copy.LocationIfFile is not null)
            {
                if (Nests.GetTag(res.Nest) == Nests.MaterialsNestTag)
                {
                    f.WriteTo(OUT, " ");
                    ExtensionInstaller.ModerniseButton(OUT, proj, res.Copy);
                    f.WriteTo(OUT, "&nbsp;");
                    AddToKey(s, keyList, ModerniseSymbol,
                        Str.Literal("Convert this extension to the more modern directory format"));
                }
            }
        }
        f.Html.NextHtmlColumnNw(OUT, 0);

        // Column 2:
        f.Html.BeginSpan(OUT, Str.Literal("smaller"));
        if (!VersionNumbers.IsNull(res.Copy.Edition.Version))
            f.WriteTo(OUT, "v&nbsp;%v", res.Copy.Edition.Version);
        else
            f.WriteTo(OUT, "--");
        f.Html.EndSpan(OUT);
        f.Html.NextHtmlColumnNw(OUT, 0);

        // Column 3:
        string opener;
        if (Nests.GetTag(res.Nest) == Nests.InternalNestTag)
        {
            opener = BuiltInSymbol;
            AddToKey(s, keyList, BuiltInSymbol, Str.Literal("Built in"));
        }
        else if (Nests.GetTag(res.Nest) == Nests.MaterialsNestTag)
        {
            opener = ProjectSpecificSymbol;
            AddToKey(s, keyList, ProjectSpecificSymbol, Str.Literal("Installed in .materials"));
        }
        else
        {
            opener = LegacyAreaSymbol;
            AddToKey(s, keyList, LegacyAreaSymbol, Str.Literal("Used from legacy extensions area"));
        }
        if (Nests.GetTag(res.Nest) == Nests.InternalNestTag)
        {
            f.Html.TagWith(OUT, "img", "%s", opener);
        }
        else if (s.IndexModulePresent)
        {
            var area = ExtensionManager.PathWithinNest(res.Nest);
            s.Html.PasteButtons.OpenFile(OUT, area, res.Copy.Edition.Work.RawAuthorName, opener);
        }
        f.Html.NextHtmlColumnW(OUT, 0);

        // Column 4:
        f.Html.BeginSpan(OUT, Str.Literal("smaller"));
        if (d == SortCeByLocation)
        {
            if (Nests.GetTag(res.Nest) == Nests.InternalNestTag) f.WriteTo(OUT, "Built in to Inform");
            else if (Nests.GetTag(res.Nest) == Nests.ExternalNestTag) f.WriteTo(OUT, "Uninstalled");
            else f.WriteTo(OUT, "Installed in this project");
        }
        else
        {
            var R = Extensions.GetRubric(Extensions.FromCopy(res.Copy));
            if (Str.Len(R) > 0) f.WriteTo(OUT, "%S", R);
            else f.WriteTo(OUT, "--");
        }
        f.Html.EndSpan(OUT);
    }

    private static void PrintRubricLine(TextStream OUT, SupervisorModule s, InbuildSearchResult res)
    {
        var f = s.Foundation;
        f.Html.BeginSpan(OUT, Str.Literal("smaller"));
        var R = Extensions.GetRubric(Extensions.FromCopy(res.Copy));
        if (Str.Len(R) > 0) f.Markdown.InformFlavoured.RenderText(OUT, R);
        var C = res.Copy.Edition.Compatibility;
        if (Str.Len(C.ParsedFrom) > 0)
        {
            if (Str.Len(R) > 0) f.WriteTo(OUT, " ");
            f.Html.OpenTag(OUT, "b");
            var proviso = Str.New();
            f.WriteTo(proviso, "%S", C.ParsedFrom);
            if (Str.GetFirstChar(proviso) == '(' && Str.GetLastChar(proviso) == ')')
            {
                Str.DeleteFirstCharacter(proviso);
                Str.DeleteLastCharacter(proviso);
            }
            f.Markdown.InformFlavoured.RenderText(OUT, proviso);
            f.Html.Close(OUT, "b");
        }
        f.Html.EndSpan(OUT);
    }

    /// <summary>Too special-purpose to belong in the foundation module.</summary>
    public static void FirstHtmlColumnWrapping(FoundationModule f, TextStream? OUT, int width, TextStream? classname,
        int cs, int leftPadding, int bottomPadding)
    {
        if (Str.Len(classname) > 0) f.Html.OpenWith(OUT, "tr", "class=\"%S\"", classname);
        else f.Html.OpenTag(OUT, "tr");
        var col = Str.New();
        f.WriteTo(col, "align=\"left\" valign=\"top\"");
        if (width > 0) f.WriteTo(col, " width=\"%d\"", width);
        if (cs > 0) f.WriteTo(col, " colspan=\"%d\"", cs);
        if (leftPadding > 0 || bottomPadding > 0)
        {
            f.WriteTo(col, " style=\"");
            if (leftPadding > 0) f.WriteTo(col, "padding-left: %dpx;", leftPadding);
            if (bottomPadding > 0) f.WriteTo(col, "padding-bottom: %dpx;", bottomPadding);
            f.WriteTo(col, "\"");
        }
        f.Html.OpenWith(OUT, "td", "%S", col);
    }

    public static void AddToKey(SupervisorModule s, List<ExtensionsKeyItem> L, string URL, TextStream gloss)
    {
        var f = s.Foundation;
        var asText = Str.New();
        f.WriteTo(asText, "%s", URL);
        var found = false;
        foreach (var e in L)
            if (Str.Eq(e.ImageUrl, asText))
                found = true;
        if (found) return;
        var eki = new ExtensionsKeyItem
        {
            ImageUrl = Str.Duplicate(asText),
            Gloss = Str.Duplicate(gloss),
            Displayed = false,
            Ideograph = Str.New(),
        };
        var OUT = eki.Ideograph;
        if (Str.Eq(asText, Str.Literal("paste")))
        {
            f.Html.OpenWith(OUT, "span", "class=\"deadactionbutton\"");
            s.Html.PasteButtons.PasteIdeograph(OUT);
            f.Html.Close(OUT, "span");
        }
        if (Str.Eq(asText, Str.Literal("install")))
        {
            f.Html.OpenWith(OUT, "span", "class=\"deadactionbutton\"");
            ExtensionInstaller.InstallIcon(f, OUT);
            f.Html.Close(OUT, "span");
        }
        if (Str.Eq(asText, Str.Literal("uninstall")))
        {
            f.Html.OpenWith(OUT, "span", "class=\"deadactionbutton\"");
            ExtensionInstaller.UninstallIcon(f, OUT);
            f.Html.Close(OUT, "span");
        }
        if (Str.Eq(asText, Str.Literal("modernise")))
        {
            f.Html.OpenWith(OUT, "span", "class=\"deadactionbutton\"");
            ExtensionInstaller.ModerniseIcon(f, OUT);
            f.Html.Close(OUT, "span");
        }
        L.Add(eki);
    }

    public static void RenderKey(SupervisorModule s, TextStream? OUT, List<ExtensionsKeyItem> L)
    {
        var f = s.Foundation;
        f.Html.OpenTag(OUT, "p");
        f.WriteTo(OUT, "Key: ");
        string[] sequence =
        [
            ProjectSpecificSymbol, BuiltInSymbol, LegacyAreaSymbol,
            HelpSymbol, RevealSymbol, PasteSymbol, ProblemSymbol,
        ];
        foreach (var symbol in sequence)
        {
            var asText = Str.New();
            f.WriteTo(asText, "%s", symbol);
            foreach (var eki in L)
            {
                if (Str.Eq(eki.ImageUrl, asText))
                {
                    RenderIcon(f, OUT, eki);
                    f.WriteTo(OUT, "&nbsp;%S &nbsp;&nbsp;", eki.Gloss);
                    eki.Displayed = true;
                }
            }
        }
        foreach (var eki in L)
        {
            if (!eki.Displayed)
            {
                RenderIcon(f, OUT, eki);
                f.WriteTo(OUT, "&nbsp;%S &nbsp;&nbsp;", eki.Gloss);
                eki.Displayed = true;
            }
        }
        f.Html.Close(OUT, "p");
    }

    public static void RenderIcon(FoundationModule f, TextStream? OUT, ExtensionsKeyItem eki)
    {
        if (Str.Len(eki.Ideograph) > 0) f.WriteTo(OUT, "%S", eki.Ideograph);
        else f.Html.TagWith(OUT, "img", "%S", eki.ImageUrl);
    }

    public static void FindUsedExtensions(InformProject proj, List<InbuildCopy> U, List<InbuildRequirement> R)
    {
        var s = proj.AsCopy.Supervisor;
        var V = Copies.ConstructProjectGraph(proj.AsCopy);
        FindUsedExtensionsR(s, V, Graphs.GetUniqueGraphScanCount(s), U, R);
    }

    private static void FindUsedExtensionsR(SupervisorModule s, BuildVertex V, int scanCount,
        List<InbuildCopy> U, List<InbuildRequirement> R)
    {
        if (V.Type == Graphs.CopyVertexType)
        {
            var C = V.AsCopy!;
            if (C.Edition.Work.Genre == s.ExtensionGenre || C.Edition.Work.Genre == s.ExtensionBundleGenre)
            {
                if (C.LastScanned != scanCount)
                {
                    U.Add(C);
                    C.LastScanned = scanCount;
                }
            }
        }
        if (V.Type == Graphs.RequirementVertexType)
        {
            if (V.AsRequirement!.Work.Genre == s.ExtensionGenre || V.AsRequirement.Work.Genre == s.ExtensionBundleGenre)
                R.Add(V.AsRequirement);
        }
        foreach (var W in V.BuildEdges) FindUsedExtensionsR(s, W, scanCount, U, R);
        foreach (var W in V.UseEdges) FindUsedExtensionsR(s, W, scanCount, U, R);
    }

    // ------------------------------------------------------------------------
    // Sorting criteria

    public static int CompareResByTitle(InbuildSearchResult e1, InbuildSearchResult e2)
    {
        var E1 = Extensions.FromCopy(e1.Copy);
        var E2 = Extensions.FromCopy(e2.Copy);
        return Extensions.CompareByTitle(E2, E1);
    }

    public static int CompareResByAuthor(InbuildSearchResult e1, InbuildSearchResult e2)
    {
        var E1 = Extensions.FromCopy(e1.Copy);
        var E2 = Extensions.FromCopy(e2.Copy);
        return Extensions.CompareByAuthor(E2, E1);
    }

    public static int CompareResByLocation(InbuildSearchResult e1, InbuildSearchResult e2)
    {
        var d = Nests.GetTag(e1.Nest) - Nests.GetTag(e2.Nest);
        if (d != 0) return d;
        return CompareResByTitle(e1, e2);
    }
}
