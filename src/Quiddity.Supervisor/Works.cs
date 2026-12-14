// Ported from Inform 7, inbuild/supervisor-module: Chapter 2/Works.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>
/// A work (upstream's <c>inbuild_work</c>): a single creation, such as an IF story or
/// an extension, identified by its genre, title and author name. The raw forms of the
/// title and author name are kept for output; the others are case-normalised, for
/// identification.
/// </summary>
public sealed class InbuildWork
{
    public InbuildGenre? Genre { get; set; }
    public TextStream AuthorName { get; internal set; } = null!;
    public TextStream RawAuthorName { get; internal set; } = null!;
    public TextStream Title { get; internal set; } = null!;
    public TextStream RawTitle { get; internal set; } = null!;

    /// <summary>The hash code derived from the above.</summary>
    public int InbuildWorkHashCode { get; internal set; }
}

public sealed partial class SupervisorModule
{
    internal InbuildWork? AWorkForStandardRules;
    internal InbuildWork? AWorkForBasicInform;
}

/// <summary>Storing, hash-coding and comparing title/author pairs (upstream's <c>Works::</c>).</summary>
public static class Works
{
    /// <summary>The hash codes run from 0 to this minus 1; it is coprime to 30011.</summary>
    public const int WorkHashCodingBase = 499;

    public static InbuildWork New(InbuildGenre? genre, TextStream? ti, TextStream? an) => NewInner(genre, ti, an, true);

    public static InbuildWork NewRaw(InbuildGenre? genre, TextStream? ti, TextStream? an) => NewInner(genre, ti, an, false);

    public static InbuildWork NewInner(InbuildGenre? genre, TextStream? ti, TextStream? an, bool norm)
    {
        var work = new InbuildWork
        {
            Genre = genre,
            RawAuthorName = Str.Duplicate(an),
            AuthorName = Str.Duplicate(an),
            RawTitle = Str.Duplicate(ti),
            Title = Str.Duplicate(ti),
        };
        if (norm)
        {
            NormaliseCasing(work.AuthorName);
            NormaliseCasing(work.Title);
        }

        // Compute the hash code, by the X 30011 algorithm, on the text Author/Title
        uint hc = 0;
        for (var i = 0; i < Str.Len(work.AuthorName); i++)
            hc = hc * 30011 + Characters.ToLower(Str.GetAt(work.AuthorName, i));
        hc = hc * 30011 + '/';
        for (var i = 0; i < Str.Len(work.Title); i++)
            hc = hc * 30011 + Characters.ToLower(Str.GetAt(work.Title, i));
        hc %= WorkHashCodingBase;
        work.InbuildWorkHashCode = (int)hc;
        return work;
    }

    /// <summary>
    /// Capitalises every word, where a word begins at the start of the text or after a
    /// space, hyphen or bracket, and lower-cases every other letter.
    /// </summary>
    public static void NormaliseCasing(TextStream? p)
    {
        var boundary = true;
        for (var i = 0; i < Str.Len(p); i++)
        {
            var c = Str.GetAt(p, i);
            if (boundary) Str.PutAt(p, i, Characters.ToUpper(c));
            else Str.PutAt(p, i, Characters.ToLower(c));
            boundary = false;
            if (c == ' ') boundary = true;
            if (c == '-') boundary = true;
            if (c == '(') boundary = true;
        }
    }

    /// <summary>As <see cref="NormaliseCasing"/>, but allowing mixed casing after the opening letter of a word.</summary>
    public static void NormaliseCasingMixed(TextStream? p)
    {
        var boundary = true;
        for (var i = 0; i < Str.Len(p); i++)
        {
            var c = Str.GetAt(p, i);
            if (boundary) Str.PutAt(p, i, Characters.ToUpper(c));
            boundary = false;
            if (c == ' ') boundary = true;
            if (c == '-') boundary = true;
            if (c == '(') boundary = true;
        }
    }

    // ------------------------------------------------------------------------
    // Printing

    public static void Write(TextStream? OUT, InbuildWork work) => work.Genre?.WriteWork?.Invoke(work.Genre, OUT, work);

    public static void WriteToHtmlFile(FoundationModule f, TextStream? OUT, InbuildWork work, bool fancy)
    {
        f.WriteTo(OUT, "%S", work.RawTitle);
        if (fancy) f.Html.BeginSpan(OUT, Str.Literal("extensionindexentry"));
        f.WriteTo(OUT, " by ");
        if (fancy) f.Html.EndSpan(OUT);
        f.WriteTo(OUT, "%S", work.RawAuthorName);
    }

    /// <summary>A link to the extension's page in the Extensions index (only sensible for extensions).</summary>
    public static void WriteLinkToHtmlFile(SupervisorModule s, TextStream? OUT, InbuildWork work)
    {
        var f = s.Foundation;
        f.Html.OpenWith(OUT, "a", "href='Extensions/%S/%S.html' style=\"text-decoration: none\"",
            work.AuthorName, work.Title);
        f.Html.BeginSpan(OUT, Str.Literal("extensionindexentry"));
        if (IsStandardRules(s, work)) f.WriteTo(OUT, "%S", work.Title);
        else WriteToHtmlFile(f, OUT, work, false);
        f.Html.EndSpan(OUT);
        f.Html.Close(OUT, "a");
    }

    /// <summary>The <c>%X</c> escape, writing the name of a work; <c>%&lt;X</c> writes an abbreviated form.</summary>
    public static void Writer(SupervisorModule s, TextStream stream, string formatString, InbuildWork? work)
    {
        var f = s.Foundation;
        switch (formatString[0])
        {
            case '<':
                if (work is null)
                {
                    f.WriteTo(stream, "source text");
                }
                else
                {
                    f.WriteTo(stream, "%S", work.RawTitle);
                    if (!IsStandardRules(s, work) && !IsBasicInform(s, work))
                        f.WriteTo(stream, " by %S", work.RawAuthorName);
                }
                break;
            case 'X':
                if (work is null) f.WriteTo(stream, "<no extension>");
                else f.WriteTo(stream, "%S by %S", work.RawTitle, work.RawAuthorName);
                break;
            default:
                InternalErrorException.Raise("bad %X extension", "inbuild/supervisor-module/Chapter 2/Works.w", 169);
                break;
        }
    }

    // ------------------------------------------------------------------------
    // Identification

    /// <summary>Whether two works are the same: not a sorting function, since the hash code is not order-preserving.</summary>
    public static bool Match(InbuildWork? w1, InbuildWork? w2)
    {
        if (w1 is null || w2 is null) InternalErrorException.Raise("bad work match", "inbuild/supervisor-module/Chapter 2/Works.w", 185);
        if (w1!.InbuildWorkHashCode != w2!.InbuildWorkHashCode) return false;
        if (!Str.EqInsensitive(w1.AuthorName, w2.AuthorName)) return false;
        if (!Str.EqInsensitive(w1.Title, w2.Title)) return false;
        return true;
    }

    /// <summary>A trichotomous comparison, slower than <see cref="Match"/>, for sorting.</summary>
    public static int Cmp(InbuildWork? w1, InbuildWork? w2)
    {
        if (w1 is null || w2 is null) InternalErrorException.Raise("bad work match", "inbuild/supervisor-module/Chapter 2/Works.w", 196);
        var d = Genres.Cmp(w1!.Genre, w2!.Genre);
        if (d == 0) d = Str.CmpInsensitive(w1.AuthorName, w2.AuthorName);
        if (d == 0) d = Str.CmpInsensitive(w1.Title, w2.Title);
        return d;
    }

    public static bool IsStandardRules(SupervisorModule s, InbuildWork? work)
    {
        s.AWorkForStandardRules ??= New(s.ExtensionGenre, Str.Literal("Standard Rules"), Str.Literal("Graham Nelson"));
        if (work is null) return false;
        return Match(work, s.AWorkForStandardRules);
    }

    public static bool IsBasicInform(SupervisorModule s, InbuildWork? work)
    {
        s.AWorkForBasicInform ??= New(s.ExtensionGenre, Str.Literal("Basic Inform"), Str.Literal("Graham Nelson"));
        if (work is null) return false;
        return Match(work, s.AWorkForBasicInform);
    }

    // ------------------------------------------------------------------------
    // Documentation links

    public static void BeginExtensionLink(FoundationModule f, TextStream? OUT, InbuildWork work, TextStream? rubric)
    {
        var link = Str.New();
        f.WriteTo(link, "href='inform://Extensions/Documentation/");
        EscapeApostrophes(f, link, work.AuthorName);
        f.WriteTo(link, "/");
        EscapeApostrophes(f, link, work.Title);
        f.WriteTo(link, ".html' ");
        if (Str.Len(rubric) > 0) f.WriteTo(link, "title=\"%S\" ", rubric);
        else f.WriteTo(link, "title=\"%X\" ", work);
        f.WriteTo(link, "style=\"text-decoration: none\"");
        f.Html.OpenWith(OUT, "a", "%S", link);
    }

    public static void EscapeApostrophes(FoundationModule f, TextStream? OUT, TextStream? S)
    {
        for (var i = 0; i < Str.Len(S); i++)
        {
            var c = Str.GetAt(S, i);
            if (c == '\'' || c == '"' || c == ' ' || c == '&' || c == '<' || c == '>' || c == '%')
                f.WriteTo(OUT, "%%%x", (int)c);
            else
                Streams.PutC(c, OUT);
        }
    }

    public static void EndExtensionLink(FoundationModule f, TextStream? OUT, InbuildWork work) => f.Html.Close(OUT, "a");
}
