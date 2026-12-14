// Ported from Inform 7, html module: Chapter 2/Installed Files.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Html;

/// <summary>
/// Locations of resource files in the Inform installation, some of which vary by
/// platform (upstream's <c>InstalledFiles::</c>).
/// </summary>
public sealed class InstalledFiles(HtmlModule h)
{
    public const int CblorbReportModelIres = 1;
    public const int DocumentationSnippetsIres = 2;
    public const int IntroBookletIres = 3;
    public const int IntroPostcardIres = 4;
    public const int LargeDefaultCoverArtIres = 5;
    public const int SmallDefaultCoverArtIres = 6;
    public const int DocumentationXrefsIres = 7;
    public const int JavascriptForStandardPagesIres = 8;
    public const int JavascriptForExtensionsIres = 9;
    public const int JavascriptForOneExtensionIres = 10;
    public const int CssSetByPlatformIres = 11;
    public const int CssForStandardPagesIres = 12;
    public const int ResourceJsonReqsIres = 13;
    public const int RegistryJsonReqsIres = 14;
    public const int InbuildJsonReqsIres = 15;
    public const int UnicodeDataIres = 16;
    public const int MitLicenseIres = 17;
    public const int Mit0LicenseIres = 18;

    private Pathname? Internal() =>
        (h.InternalPath ?? throw new InvalidOperationException("the html module's InternalPath hook is not set"))();

    public Filename Filename(int ires)
    {
        var internalPath = Internal();
        var misc = Pathnames.Down(internalPath, Str.Literal("Miscellany"));
        var models = Pathnames.Down(internalPath, Str.Literal("HTML"));
        switch (ires)
        {
            case DocumentationSnippetsIres: return Filenames.In(misc, Str.Literal("definitions.html"));
            case IntroBookletIres: return Filenames.In(misc, Str.Literal("IntroductionToIF.pdf"));
            case IntroPostcardIres: return Filenames.In(misc, Str.Literal("Postcard.pdf"));
            case LargeDefaultCoverArtIres: return Filenames.In(misc, Str.Literal("DefaultCover.jpg"));
            case SmallDefaultCoverArtIres: return Filenames.In(misc, Str.Literal("Small Cover.jpg"));
            case ResourceJsonReqsIres: return Filenames.In(misc, Str.Literal("resource.jsonr"));
            case RegistryJsonReqsIres: return Filenames.In(misc, Str.Literal("registry.jsonr"));
            case InbuildJsonReqsIres: return Filenames.In(misc, Str.Literal("inbuild.jsonr"));
            case UnicodeDataIres: return Filenames.In(misc, Str.Literal("UnicodeData.txt"));
            case MitLicenseIres: return Filenames.In(misc, Str.Literal("MIT.html"));
            case Mit0LicenseIres: return Filenames.In(misc, Str.Literal("MIT-0.html"));

            case CblorbReportModelIres: return VariedByPlatform(models, Str.Literal("CblorbModel.html"));
            case DocumentationXrefsIres: return VariedByPlatform(models, Str.Literal("xrefs.txt"));
            case JavascriptForStandardPagesIres: return VariedByPlatform(models, Str.Literal("main.js"));
            case JavascriptForExtensionsIres: return VariedByPlatform(models, Str.Literal("extensions.js"));
            case JavascriptForOneExtensionIres: return VariedByPlatform(models, Str.Literal("extensionfile.js"));
            case CssSetByPlatformIres: return VariedByPlatform(models, Str.Literal("platform.css"));
            case CssForStandardPagesIres: return VariedByPlatform(models, Str.Literal("main.css"));
        }
        return InternalErrorException.Raise<Filename>("unknown installation resource file", "services/html-module/Chapter 2/Installed Files.w", 74);
    }

    /// <summary>
    /// The file <c>PLATFORM-leafname</c> in <paramref name="models"/> if it exists,
    /// otherwise <c>leafname</c>, where the platform is <see cref="FoundationModule.PlatformName"/>.
    /// </summary>
    public Filename VariedByPlatform(Pathname? models, TextStream? leafname) =>
        VariedByNamedPlatform(models, leafname, Str.Literal(h.Foundation.PlatformName));

    /// <summary>As <see cref="Filename"/>, but for a named platform, if one is given.</summary>
    public Filename FilenameForPlatform(int ires, TextStream? platform)
    {
        if (Str.Len(platform) == 0) return Filename(ires);
        var models = Pathnames.Down(Internal(), Str.Literal("HTML"));
        switch (ires)
        {
            case CblorbReportModelIres: return VariedByNamedPlatform(models, Str.Literal("CblorbModel.html"), platform);
            case DocumentationXrefsIres: return VariedByNamedPlatform(models, Str.Literal("xrefs.txt"), platform);
            case JavascriptForStandardPagesIres: return VariedByNamedPlatform(models, Str.Literal("main.js"), platform);
            case JavascriptForExtensionsIres: return VariedByNamedPlatform(models, Str.Literal("extensions.js"), platform);
            case JavascriptForOneExtensionIres: return VariedByNamedPlatform(models, Str.Literal("extensionfile.js"), platform);
            case CssSetByPlatformIres: return VariedByNamedPlatform(models, Str.Literal("platform.css"), platform);
            case CssForStandardPagesIres: return VariedByNamedPlatform(models, Str.Literal("main.css"), platform);
        }
        return Filename(ires);
    }

    public Filename VariedByNamedPlatform(Pathname? models, TextStream? leafname, TextStream? platform)
    {
        var variation = Str.New();
        h.Foundation.WriteTo(variation, "%S-%S", platform, leafname);
        var f = Filenames.In(models, variation);
        if (!TextFiles.Exists(h.Foundation, f)) f = Filenames.In(models, leafname);
        return f;
    }

    /// <summary>A file describing the structure of the index.</summary>
    public Filename IndexStructureFile(TextStream? leaf) =>
        Filenames.In(Pathnames.Down(Internal(), Str.Literal("Miscellany")), leaf);
}
