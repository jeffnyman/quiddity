// Ported from Inform 7, inbuild/supervisor-module: Chapter 2/Requirements.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>
/// A requirement (upstream's <c>inbuild_requirement</c>): the criteria for a search,
/// as a work whose blank fields are unspecified, and a range of versions.
/// </summary>
public sealed class InbuildRequirement
{
    public InbuildWork Work { get; set; } = null!;
    public SemverRange VersionRange { get; set; } = null!;
}

/// <summary>Specifying subsets of works (upstream's <c>Requirements::</c>).</summary>
public static class Requirements
{
    public static InbuildRequirement New(InbuildWork work, SemverRange R) => new() { Work = work, VersionRange = R };

    public static InbuildRequirement AnyVersionOf(InbuildWork work) => New(work, VersionNumberRanges.AnyRange());

    public static InbuildRequirement AnythingOfGenre(InbuildGenre? G) =>
        AnyVersionOf(Works.New(G, Str.Literal(""), Str.Literal("")));

    public static InbuildRequirement Anything() => AnythingOfGenre(null);

    /// <summary>
    /// Parses a comma-separated list of clauses, such as
    /// <c>genre=extension,author=Emily Short,title=Locksmith,min=6.1-alpha.2,max=17.2</c>,
    /// writing the first error, if any, to <paramref name="errors"/>. The empty text is
    /// legal, and imposes no requirement.
    /// </summary>
    public static InbuildRequirement FromText(SupervisorModule s, TextStream? T, TextStream? errors)
    {
        var req = Anything();
        var from = 0;
        for (var at = 0; at < Str.Len(T); at++)
        {
            var c = Str.GetAt(T, at);
            if (c == ',')
            {
                var initial = Str.New();
                Str.Substr(initial, Str.At(T, from), Str.At(T, at));
                ImposeClause(s, req, initial, errors);
                from = at + 1;
            }
        }
        if (from < Str.Len(T))
        {
            var final = Str.New();
            Str.Substr(final, Str.At(T, from), Str.End(T));
            ImposeClause(s, req, final, errors);
        }
        return req;
    }

    /// <summary>Imposes one clause, which must be <c>all</c> or take the form <c>term=value</c>.</summary>
    public static void ImposeClause(SupervisorModule s, InbuildRequirement req, TextStream T, TextStream? errors)
    {
        var f = s.Foundation;
        Str.TrimWhiteSpace(T);
        if (Str.Eq(T, Str.Literal("all"))) return;

        var term = Str.New();
        var value = Str.New();
        for (var at = 0; at < Str.Len(T); at++)
        {
            var c = Str.GetAt(T, at);
            if (c == '=')
            {
                Str.Substr(term, Str.Start(T), Str.At(T, at));
                Str.Substr(value, Str.At(T, at + 1), Str.End(T));
                break;
            }
        }
        Str.TrimWhiteSpace(term);
        Str.TrimWhiteSpace(value);
        if (Str.Len(term) > 0 && Str.Len(value) > 0)
        {
            // Deal with a term-value pair
            if (Str.Eq(term, Str.Literal("genre")))
            {
                var G = Genres.ByName(s, value);
                if (G is not null) req.Work.Genre = G;
                else if (Str.Len(errors) == 0)
                    f.WriteTo(errors, "not a valid genre: '%S'", value);
            }
            else if (Str.Eq(term, Str.Literal("title")))
            {
                Str.Copy(req.Work.Title, value);
            }
            else if (Str.Eq(term, Str.Literal("author")))
            {
                Str.Copy(req.Work.AuthorName, value);
            }
            else if (Str.Eq(term, Str.Literal("version")))
            {
                var V = Semver(f, value, errors);
                req.VersionRange = VersionNumberRanges.CompatibilityRange(V);
            }
            else if (Str.Eq(term, Str.Literal("min")))
            {
                var V = Semver(f, value, errors);
                req.VersionRange = VersionNumberRanges.AtLeastRange(V);
            }
            else if (Str.Eq(term, Str.Literal("max")))
            {
                var V = Semver(f, value, errors);
                req.VersionRange = VersionNumberRanges.AtMostRange(V);
            }
            else
            {
                if (Str.Len(errors) == 0)
                    f.WriteTo(errors, "no such term as '%S'", term);
            }
        }
        else
        {
            if (Str.Len(errors) == 0)
                f.WriteTo(errors, "clause not in the form 'term=value': '%S'", T);
        }
    }

    public static SemanticVersionNumber Semver(FoundationModule f, TextStream? value, TextStream? errors)
    {
        var V = VersionNumbers.FromText(value);
        if (VersionNumbers.IsNull(V))
            if (Str.Len(errors) == 0)
                f.WriteTo(errors, "not a valid version number: '%S'", value);
        return V;
    }

    // ------------------------------------------------------------------------
    // Writing

    /// <summary>The inverse of <see cref="FromText"/>, in the same notation.</summary>
    public static void Write(FoundationModule f, TextStream? OUT, InbuildRequirement? req)
    {
        if (req is null)
        {
            f.WriteTo(OUT, "<none>");
            return;
        }
        var claused = false;
        if (req.Work.Genre is not null)
        {
            if (claused) f.WriteTo(OUT, ",");
            claused = true;
            f.WriteTo(OUT, "genre=%S", req.Work.Genre.GenreName);
        }
        if (Str.Len(req.Work.Title) > 0)
        {
            if (claused) f.WriteTo(OUT, ",");
            claused = true;
            f.WriteTo(OUT, "work=%S", req.Work.Title);
        }
        if (Str.Len(req.Work.AuthorName) > 0)
        {
            if (claused) f.WriteTo(OUT, ",");
            claused = true;
            f.WriteTo(OUT, "author=%S", req.Work.AuthorName);
        }
        if (!VersionNumberRanges.IsAnyRange(req.VersionRange))
        {
            if (claused) f.WriteTo(OUT, ",");
            claused = true;
            f.WriteTo(OUT, "range=");
            VersionNumberRanges.WriteRange(OUT, req.VersionRange);
        }
        if (!claused) f.WriteTo(OUT, "all");
    }

    // ------------------------------------------------------------------------
    // Meeting requirements

    /// <summary>Whether an edition meets a requirement.</summary>
    public static bool Meets(InbuildEdition edition, InbuildRequirement? req)
    {
        if (req is null) return true;
        if (req.Work is not null)
        {
            if (req.Work.Genre is not null)
                if (!Genres.Equivalent(req.Work.Genre, edition.Work.Genre!))
                    return false;
            if (Str.Len(req.Work.Title) > 0)
                if (Str.NeInsensitive(req.Work.Title, edition.Work.Title))
                    return false;
            if (Str.Len(req.Work.AuthorName) > 0)
                if (Str.NeInsensitive(req.Work.AuthorName, edition.Work.AuthorName))
                    return false;
        }
        return VersionNumberRanges.InRange(edition.Version, req.VersionRange);
    }

    /// <summary>
    /// A weak test that requirement A is stronger than requirement B for the same work:
    /// it catches only the case where B imposes no version constraints.
    /// </summary>
    public static bool Trumps(InbuildRequirement? A, InbuildRequirement? B)
    {
        if (B is null) return true;
        if (A is null) return false;
        if (B.Work is not null)
        {
            if (B.Work.Genre is not null)
                if (B.Work.Genre != A.Work.Genre)
                    return false;
            if (Str.Len(B.Work.Title) > 0)
                if (Str.NeInsensitive(B.Work.Title, A.Work.Title))
                    return false;
            if (Str.Len(B.Work.AuthorName) > 0)
                if (Str.NeInsensitive(B.Work.AuthorName, A.Work.AuthorName))
                    return false;
        }
        if (VersionNumberRanges.IsAnyRange(B.VersionRange)) return true;
        return false;
    }
}
