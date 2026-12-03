// Ported from Inform 7, inbuild/supervisor-module: Chapter 7/Index Markup Notations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>
/// A notation for marking up an index entry with its category (upstream's
/// <c>index_markup_notation</c>): for example, <c>^^{taking+action+}</c> marks "taking" as
/// being in the category "action", with an empty left pattern and the right pattern
/// <c>+action+</c>.
/// </summary>
public sealed class IndexMarkupNotation
{
    /// <summary>Upstream's <c>MAX_PATTERN_LENGTH</c>: patterns are held in wide C strings of this size.</summary>
    public const int MaxPatternLength = 1024;

    public string LeftPattern = "";
    public int LeftWidth;
    public string RightPattern = "";
    public int RightWidth;
    public IndexingCategory Category = null!;
}

/// <summary>Upstream's <c>IndexMarkupNotations::</c>.</summary>
public static class IndexMarkupNotations
{
    public static IndexMarkupNotation Add(CompiledDocumentation cd, TextStream? L, TextStream? R,
        IndexingCategory category)
    {
        var imn = new IndexMarkupNotation
        {
            Category = category,
            LeftPattern = AsWideString(L),
            RightPattern = AsWideString(R),
            LeftWidth = Str.Len(L),
            RightWidth = Str.Len(R),
        };
        cd.Id.Notations.Add(imn);
        return imn;
    }

    /// <summary>
    /// Upstream's <c>Str::copy_to_wide_string</c> into a buffer of
    /// <see cref="IndexMarkupNotation.MaxPatternLength"/> characters, which keeps at most
    /// one fewer than that, and stops at a zero character.
    /// </summary>
    private static string AsWideString(TextStream? text)
    {
        var sb = new System.Text.StringBuilder();
        for (var i = 0; i < Str.Len(text) && i < IndexMarkupNotation.MaxPatternLength - 1; i++)
        {
            var c = Str.GetAt(text, i);
            if (c == 0) break;
            sb.Append(char.ConvertFromUtf32((int)c));
        }
        return sb.ToString();
    }

    public static int LeftWidth(IndexMarkupNotation? imn) => imn?.LeftWidth ?? 0;

    public static int RightWidth(IndexMarkupNotation? imn) => imn?.RightWidth ?? 0;

    public static IndexingCategory Category(IndexMarkupNotation imn) => imn.Category;

    public static IndexMarkupNotation? Match(CompiledDocumentation cd, TextStream? text)
    {
        foreach (var imn in cd.Id.Notations)
            if (Str.BeginsWithWideString(text, imn.LeftPattern))
                if (Str.EndsWithWideString(text, imn.RightPattern))
                    return imn;
        return null;
    }
}
