// Ported from inweb, literate module: Chapter 5/Weaving Details.w, and the parts of
// Chapter 5/Patterns.w called when reading WCL declarations
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>
/// Weave patterns (upstream's <c>Patterns::</c>). Reading WCL calls these when it meets a
/// <c>Pattern</c> declaration or a <c>Patterns</c> directory; <c>Patterns.cs</c> implements
/// the partial methods.
/// </summary>
public sealed partial class Patterns(LiterateModule lit)
{
    public LiterateModule Literate { get; } = lit;

    public void ParseDeclaration(WclDeclaration d) => ParseDeclarationImpl(d);

    public void ResolveDeclaration(WclDeclaration d) => ResolveDeclarationImpl(d);

    /// <summary>Reads the patterns in a directory, as a Miscellany declaration, or returns null.</summary>
    public WclDeclaration? ParseDirectory(Pathname? p)
    {
        WclDeclaration? result = null;
        ParseDirectoryImpl(p, ref result);
        return result;
    }

    partial void ParseDeclarationImpl(WclDeclaration d);

    partial void ResolveDeclarationImpl(WclDeclaration d);

    partial void ParseDirectoryImpl(Pathname? p, ref WclDeclaration? result);
}

/// <summary>Upstream's <c>ls_web_weaving_details</c>, attached to a web as its weaving reference.</summary>
public sealed class LsWebWeavingDetails
{
    /// <summary>Upstream's <c>as_ebook</c>.</summary>
    public Ebook? AsEbook;

    public Pathname? RedirectWeavesTo;
}

/// <summary>Upstream's <c>ls_chapter_weaving_details</c>.</summary>
public sealed class LsChapterWeavingDetails
{
    /// <summary>Upstream's <c>ch_weave</c>, a <c>weave_order</c>.</summary>
    public object? ChWeave;
}

/// <summary>Upstream's <c>ls_section_weaving_details</c>.</summary>
public sealed class LsSectionWeavingDetails
{
    /// <summary>Upstream's <c>sect_weave</c>, a <c>weave_order</c>.</summary>
    public object? SectWeave;

    public Filename? SectWeaveTo;
}

/// <summary>
/// Weaving details kept on webs, chapters and sections (upstream's <c>WeavingDetails::</c>):
/// the accessors needed outside the weaver. As upstream, the web and chapter accessors
/// assume that weaving details have been attached.
/// </summary>
public static partial class WeavingDetails
{
    public static Ebook? GetAsEbook(LsWeb w) => ((LsWebWeavingDetails)w.WeavingRef!).AsEbook;

    public static Pathname? GetRedirectWeavesTo(LsWeb w) => ((LsWebWeavingDetails)w.WeavingRef!).RedirectWeavesTo;

    public static object? GetChWeave(LsChapter c) => ((LsChapterWeavingDetails)c.WeavingRef!).ChWeave;

    public static object? GetSectWeave(LsSection s) => ((LsSectionWeavingDetails)s.WeavingRef!).SectWeave;

    public static Filename? GetSectionWeaveTo(LsSection s) =>
        s.WeavingRef is null ? null : ((LsSectionWeavingDetails)s.WeavingRef).SectWeaveTo;
}
