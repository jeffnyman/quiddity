// Ported from Inform 7, inbuild/supervisor-module: Chapter 2/Editions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Arch;
using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>
/// An edition (upstream's <c>inbuild_edition</c>): a particular version-numbered form
/// of a work, and the virtual machines it is compatible with.
/// </summary>
public sealed class InbuildEdition
{
    public InbuildWork Work { get; set; } = null!;
    public SemanticVersionNumber Version;
    public CompatibilitySpecification Compatibility { get; set; } = null!;
}

public sealed partial class SupervisorModule
{
    /// <summary>Upstream's <c>canonical_leaves_have_versions</c>.</summary>
    internal bool CanonicalLeavesHaveVersions = true;
}

/// <summary>Numbered versions of works (upstream's <c>Editions::</c>).</summary>
public static class Editions
{
    public static InbuildEdition New(InbuildWork work, SemanticVersionNumber version) => new()
    {
        Work = work,
        Version = version,
        Compatibility = Quiddity.Arch.Compatibility.All(),
    };

    public static void Write(FoundationModule f, TextStream? OUT, InbuildEdition E)
    {
        Works.Write(OUT, E.Work);
        var V = E.Version;
        if (!VersionNumbers.IsNull(V)) f.WriteTo(OUT, " v%v", V);
    }

    public static void SetCanonicalLeavesHaveVersions(SupervisorModule s, bool which) =>
        s.CanonicalLeavesHaveVersions = which;

    /// <summary>
    /// The leafname, without filename extension, of the canonical location of a copy of
    /// the edition in a nest: for example, <c>Marbles-v2_1</c>.
    /// </summary>
    public static void WriteCanonicalLeaf(SupervisorModule s, TextStream? OUT, InbuildEdition E)
    {
        var f = s.Foundation;
        f.WriteTo(OUT, "%S", E.Work.Title);
        if (s.CanonicalLeavesHaveVersions && !VersionNumbers.IsNull(E.Version))
        {
            var vn = Str.New();
            f.WriteTo(vn, "-v%v", E.Version);
            for (var i = 0; i < Str.Len(vn); i++)
            {
                if (Str.GetAt(vn, i) == '.') Streams.PutC('_', OUT);
                else Streams.PutC(Str.GetAt(vn, i), OUT);
            }
        }
    }

    /// <summary>For <c>-inspect</c>.</summary>
    public static void Inspect(SupervisorModule s, TextStream? OUT, InbuildEdition E)
    {
        Write(s.Foundation, OUT, E);
        if (!Quiddity.Arch.Compatibility.TestUniversal(E.Compatibility))
        {
            s.Foundation.WriteTo(OUT, " (");
            s.Arch.Compatibility.Write(OUT, E.Compatibility);
            s.Foundation.WriteTo(OUT, ")");
        }
    }

    /// <summary>For sorting search results.</summary>
    public static int Cmp(InbuildEdition E1, InbuildEdition E2)
    {
        var r = Works.Cmp(E1.Work, E2.Work);
        if (r == 0) r = VersionNumbers.Cmp(E1.Version, E2.Version);
        return r;
    }
}
