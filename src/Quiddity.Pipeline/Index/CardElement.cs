// Ported from Inform 7, inter/index-module: Chapter 3/Card Element.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Index;

/// <summary>
/// The Library Card element (Cd) of the index, presenting the bibliographic data
/// (upstream's <c>CardElement::</c>).
/// </summary>
public static class CardElement
{
    public static void Render(TextStream? OUT, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var I = Indexing.GetTree(session);
        var pack = InterPackage.FromUrl(I, Str.Literal("/main/completion/bibliographic"));

        html.Open(OUT, "p");
        IndexUtilities.Anchor(OUT, Str.Literal("LCARD"), session);
        html.BeginHtmlTableBg(OUT, null, false, 0, 3, 3, 0, 0, Str.Literal("bg_images/indexcard.png"));
        LibraryCardEntry(OUT, "Story title", pack, "^title", "Untitled", session);
        LibraryCardEntry(OUT, "Story author", pack, "^author", "Anonymous", session);
        LibraryCardEntry(OUT, "Story headline", pack, "^headline", "An Interactive Fiction", session);
        LibraryCardEntry(OUT, "Story genre", pack, "^genre", "Fiction", session);
        var E = unchecked((int)Metadata.ReadOptionalNumeric(pack, Str.Literal("^episode")));
        var seriesName = Metadata.OptionalTextual(pack, Str.Literal("^series"));
        if (seriesName is not null)
        {
            var episodeText = Str.New();
            f.WriteTo(episodeText, "%d of %S", E, seriesName);
            LibraryCardEntry(OUT, "Episode", pack, null, episodeText, session);
        }
        LibraryCardEntry(OUT, "Release number", pack, "^release", "1", session);
        var versionNumber = Metadata.OptionalTextual(pack, Str.Literal("^version"));
        if (versionNumber is not null)
        {
            var versionText = Str.New();
            f.WriteTo(versionText, "%S", versionNumber);
            if (Str.IncludesCharacter(versionText, '.') ||
                Str.IncludesCharacter(versionText, '+') ||
                Str.IncludesCharacter(versionText, '-'))
                LibraryCardEntry(OUT, "Full version number", pack, null, versionText, session);
        }
        if (Metadata.OptionalTextual(pack, Str.Literal("^serial")) is not null)
            LibraryCardEntry(OUT, "Serial code", pack, "^serial", "Unspecified", session);
        LibraryCardEntry(OUT, "Story creation year", pack, "^year", "(This year)", session);
        LibraryCardEntry(OUT, "Language of play", pack, "^language", "English", session);
        LibraryCardEntry(OUT, "IFID number", pack, "^IFID", (TextStream?)null, session);
        LibraryCardEntry(OUT, "Story description", pack, "^description", "None", session);
        if (Metadata.OptionalTextual(pack, Str.Literal("^licence")) is not null)
            LibraryCardEntry(OUT, "Licence", pack, "^licence", "Unspecified", session);
        if (Metadata.OptionalTextual(pack, Str.Literal("^copyright")) is not null)
            LibraryCardEntry(OUT, "Copyright", pack, "^copyright", "Unspecified", session);
        if (Metadata.OptionalTextual(pack, Str.Literal("^origin")) is not null)
            LibraryCardEntry(OUT, "Origin URL", pack, "^origin", "Unspecified", session);
        if (Metadata.OptionalTextual(pack, Str.Literal("^rights")) is not null)
            LibraryCardEntry(OUT, "Rights history", pack, "^rights", "Unspecified", session);
        html.EndHtmlTable(OUT);
        html.Close(OUT, "p");
    }

    private static void LibraryCardEntry(TextStream? OUT, string field, InterPackage? pack,
        string? key, string t, IndexSession session) =>
        LibraryCardEntry(OUT, field, pack, key, Str.Literal(t), session);

    public static void LibraryCardEntry(TextStream? OUT, string field, InterPackage? pack,
        string? key, TextStream? t, IndexSession session)
    {
        var html = session.Html;
        var keyText = key is null ? null : Str.Literal(key);
        var cls = Str.Eq(keyText, Str.Literal("^title")) ? "librarycardtitle" : "librarycardother";
        html.FirstHtmlColumnNowrap(OUT, 0, null);
        html.BeginSpan(OUT, Str.Literal(cls));
        html.BeginSpan(OUT, Str.Literal("typewritten"));
        session.F.WriteTo(OUT, "%s", field);
        html.EndSpan(OUT);
        html.EndSpan(OUT);
        html.NextHtmlColumn(OUT, 0);
        html.BeginSpan(OUT, Str.Literal(cls));
        html.BeginSpan(OUT, Str.Literal("typewritten"));
        html.Open(OUT, "b");
        IndexVariable(OUT, pack, keyText, t, session);
        html.Close(OUT, "b");
        html.EndSpan(OUT);
        html.EndSpan(OUT);
        html.EndHtmlRow(OUT);
    }

    public static void IndexVariable(TextStream? OUT, InterPackage? pack, TextStream? key, TextStream? t,
        IndexSession session)
    {
        if (key is not null)
        {
            if (Str.Eq(key, Str.Literal("^release")))
            {
                var R = unchecked((int)Metadata.ReadOptionalNumeric(pack, key));
                if (R > 0) { session.F.WriteTo(OUT, "%d", R); return; }
            }
            else
            {
                var matter = Metadata.OptionalTextual(pack, key);
                if (matter is not null) { session.F.WriteTo(OUT, "%S", matter); return; }
            }
        }
        session.F.WriteTo(OUT, "%S", t);
    }
}
