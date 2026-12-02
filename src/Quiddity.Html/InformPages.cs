// Ported from Inform 7, html module: Chapter 2/Inform Pages.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Html;

/// <summary>
/// The header and footer of HTML pages which the Inform tools generate, using the
/// installation's stylesheets (upstream's <c>InformPages::</c>).
/// </summary>
public sealed class InformPages(HtmlModule h)
{
    /// <summary>
    /// Begins a page with the given title and the installed JavaScript file
    /// <paramref name="jsIres"/> (one of the <see cref="InstalledFiles"/> resource numbers).
    /// </summary>
    public void Header(TextStream? output, TextStream? title, int jsIres, object? state) =>
        h.Foundation.Html.Header(output, title,
            h.InstalledFiles.Filename(InstalledFiles.CssSetByPlatformIres),
            h.InstalledFiles.Filename(InstalledFiles.CssForStandardPagesIres),
            h.InstalledFiles.Filename(jsIres),
            null,
            state);

    public void Footer(TextStream? output) => h.Foundation.Html.Footer(output);
}
