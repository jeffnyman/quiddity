// Ported from Inform 7, inbuild/supervisor-module: Chapter 2/Genres.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

// The method functions a genre can provide (upstream's GENRE_*_MTID method types).
// Each takes the genre first, as upstream's do.

/// <summary>Writes text sufficient to identify a work, e.g., "Locksmith by Emily Short".</summary>
public delegate void GenreWriteWork(InbuildGenre gen, TextStream? OUT, InbuildWork work);

/// <summary>
/// Looks at a textual file locator to see if it refers to a copy of a work of the genre;
/// if so, creates the copy and sets <paramref name="C"/> to it, and otherwise leaves it
/// unchanged. <paramref name="directoryStatus"/> is true if the locator is known to be
/// a directory, false if known to be a file, and null if not known.
/// </summary>
public delegate void GenreClaimAsCopy(InbuildGenre gen, ref InbuildCopy? C, TextStream arg, TextStream ext,
    bool? directoryStatus);

/// <summary>Searches a nest for copies of works of the genre which meet the requirement.</summary>
public delegate void GenreSearchNestFor(InbuildGenre gen, InbuildNest N, InbuildRequirement req,
    List<InbuildSearchResult> searchResults);

/// <summary>Reads the Inform source text of a copy, by feeding it into the lexer.</summary>
public delegate void GenreReadSourceTextFor(InbuildGenre gen, InbuildCopy C);

/// <summary>Finalises a copy's internal representation, such as its build graph.</summary>
public delegate void GenreConstructGraph(InbuildGenre gen, InbuildCopy C);

/// <summary>Prepares a copy for building, and can change the vertex to build from.</summary>
public delegate void GenreBuildingSoon(InbuildGenre gen, InbuildCopy C, ref BuildVertex V);

/// <summary>Copies (or syncs) a copy to its canonical place in a nest.</summary>
public delegate int GenreCopyToNest(InbuildGenre gen, InbuildCopy C, InbuildNest N, bool syncing,
    BuildMethodology meth);

/// <summary>Writes documentation on the edition, if it provides any.</summary>
public delegate void GenreDocument(InbuildGenre gen, InbuildCopy C, Pathname? dest, Filename? sitemap);

/// <summary>Updates the copy to the latest format, returning true if any work was done.</summary>
public delegate bool GenreModernise(InbuildGenre gen, InbuildCopy C, TextStream? OUT);

/// <summary>
/// A genre of work managed by the supervisor (upstream's <c>inbuild_genre</c>): kits,
/// extensions, projects and so on. The rules for managing works of a genre are its
/// methods, which its manager provides; upstream's <c>METHOD_ADD(G, X_MTID, f)</c> is
/// <c>G.X = f</c>, and a method not provided does nothing (or returns 0 or false).
/// </summary>
public sealed class InbuildGenre : Allocated
{
    /// <summary>The supervisor module this genre belongs to.</summary>
    public SupervisorModule Supervisor { get; internal set; } = null!;

    public TextStream GenreName { get; internal set; } = null!;
    public TextStream MetadataTypeName { get; internal set; } = null!;
    public bool StoredInNests { get; internal set; }
    public int GenreClass { get; internal set; }

    public GenreWriteWork? WriteWork { get; set; }
    public GenreClaimAsCopy? ClaimAsCopy { get; set; }
    public GenreSearchNestFor? SearchNestFor { get; set; }
    public GenreReadSourceTextFor? ReadSourceTextFor { get; set; }
    public GenreConstructGraph? ConstructGraph { get; set; }
    public GenreBuildingSoon? BuildingSoon { get; set; }
    public GenreCopyToNest? CopyToNest { get; set; }
    public GenreDocument? Document { get; set; }
    public GenreModernise? Modernise { get; set; }
}

/// <summary>The different sorts of work managed by the supervisor (upstream's <c>Genres::</c>).</summary>
public static class Genres
{
    public static InbuildGenre New(SupervisorModule s, TextStream? name, TextStream? md, bool nested)
    {
        var gen = s.Foundation.Memory.Create<InbuildGenre>();
        gen.Supervisor = s;
        gen.GenreName = Str.Duplicate(name);
        gen.MetadataTypeName = Str.Duplicate(md);
        gen.StoredInNests = nested;
        gen.GenreClass = 0;
        return gen;
    }

    public static TextStream? Name(InbuildGenre? G)
    {
        if (G is null) return Str.Literal("(none)");
        return G.GenreName;
    }

    public static TextStream? MetadataTypeName(InbuildGenre? G)
    {
        if (G is null) return Str.Literal("(none)");
        return G.MetadataTypeName;
    }

    /// <summary>Whether copies of works of this genre can be stored in nests.</summary>
    public static bool StoredInNests(InbuildGenre? G)
    {
        if (G is null) return false;
        return G.StoredInNests;
    }

    /// <summary>Identifies a genre by name, as the requirements parser needs.</summary>
    public static InbuildGenre? ByName(SupervisorModule s, TextStream? name)
    {
        foreach (var G in s.Foundation.Memory.LoopOver<InbuildGenre>())
            if (Str.EqInsensitive(G.GenreName, name))
                return G;
        return null;
    }

    /// <summary>Whether two genres are equivalently good when searching.</summary>
    public static bool Equivalent(InbuildGenre G1, InbuildGenre G2)
    {
        if (G1 == G2) return true;
        if (G1.GenreClass != 0 && G1.GenreClass == G2.GenreClass) return true;
        return false;
    }

    public static void PlaceInClass(InbuildGenre G, int c) => G.GenreClass = c;

    /// <summary>For sorting search results: genres in order of creation.</summary>
    public static int Cmp(InbuildGenre? G1, InbuildGenre? G2)
    {
        if (G1 is null || G2 is null) InternalErrorException.Raise("bad genre match", "inbuild/supervisor-module/Chapter 2/Genres.w", 85);
        if (G1!.AllocationId < G2!.AllocationId) return -1;
        if (G1.AllocationId > G2.AllocationId) return 1;
        return 0;
    }
}
