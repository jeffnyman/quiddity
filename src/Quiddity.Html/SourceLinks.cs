// Ported from Inform 7, html module: Chapter 2/Source Links.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Html;

/// <summary>
/// Links from HTML pages to positions in the source text, which the Inform user
/// interface follows when clicked (upstream's <c>SourceLinks::</c>).
/// </summary>
public sealed class SourceLinks(HtmlModule h)
{
    /// <summary>
    /// The case (an upper-case letter) used to open source files in a test case, or 0
    /// (upstream's <c>source_link_case</c>).
    /// </summary>
    public uint SourceLinkCase { get; private set; }

    public void SetCase(TextStream? p) => SourceLinkCase = Characters.ToUpper(Str.GetFirstChar(p));

    /// <summary>
    /// Writes a link to a source location, if it has a file, preceded by a space (a
    /// non-breaking one if <paramref name="nonbreakingSpace"/> is set).
    /// </summary>
    public void Link(TextStream? output, SourceLocation sl, bool nonbreakingSpace)
    {
        if (sl.FileOfOrigin is null) return;
        var f = h.Foundation;
        var fn = Str.New();
        f.WriteTo(fn, "%f", TextFromFiles.GetFilename(sl.FileOfOrigin));

        // Remove the link abbreviation path, if there is one.
        var abbrev = f.Html.GetLinkAbbreviationPath();
        if (abbrev is not null)
        {
            var pp = Str.New();
            f.WriteTo(pp, "%p", abbrev);
            var n = Str.Len(pp);
            if (Str.PrefixEq(fn, pp, n)) Str.DeleteNCharacters(fn, n + 1);
        }

        // Remove any initial "Source" folder.
        if (Str.BeginsWithWideString(fn, "Source") && Platform.IsFolderSeparator(Str.GetAt(fn, 6)))
            Str.DeleteNCharacters(fn, 7);

        f.WriteTo(output, nonbreakingSpace ? "&nbsp;" : " ");
        if (SourceLinkCase != 0)
            f.Html.OpenWith(output, "a", "href=\"source:%S?case=%c#line%d\"", fn, SourceLinkCase, sl.LineNumber);
        else
            f.Html.OpenWith(output, "a", "href=\"source:%S#line%d\"", fn, sl.LineNumber);
        f.Html.TagWith(output, "img", "border=0 src=inform:/doc_images/Reveal.png");
        f.Html.Close(output, "a");
    }
}
