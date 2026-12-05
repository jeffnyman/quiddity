// Ported from Inform 7, inter/index-module: Chapter 2/Index Locations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Index;

/// <summary>Where the files of the index are written (upstream's <c>IndexLocations::</c>).</summary>
public static class IndexLocations
{
    /// <summary>The folder of the index, which the tool decides.</summary>
    public static Pathname? Path(IndexModule m) => m.PathIndex?.Invoke();

    /// <summary>An XML file recording where the headings are in the source text.</summary>
    public static Filename XmlHeadingsFilename(IndexModule m) => Filenames.In(Path(m), Str.Literal("Headings.xml"));

    /// <summary>
    /// The filename for a page of the index: in the <c>Details</c> folder, as
    /// <c>N_S</c>, if <paramref name="N"/> is not negative.
    /// </summary>
    public static Filename Filename(IndexModule m, TextStream? S, int N)
    {
        if (N >= 0)
        {
            var fullLeafname = Str.New();
            m.Foundation.WriteTo(fullLeafname, "%d_%S", N, S);
            return Filenames.In(DetailsPath(m), fullLeafname);
        }
        return Filenames.In(Path(m), S);
    }

    public static Pathname? DetailsPath(IndexModule m)
    {
        var P = Pathnames.Down(Path(m), Str.Literal("Details"));
        if (Pathnames.CreateInFileSystem(m.Foundation, P)) return P;
        return null;
    }
}
