// Ported from Inform 7, inbuild/supervisor-module: Chapter 3/Incremental Building.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Globalization;
using Quiddity.Foundation;

namespace Quiddity.Supervisor;

public sealed partial class SupervisorModule
{
    /// <summary>Upstream's <c>trace_ibg</c>, set by <c>-build-trace</c>.</summary>
    internal bool TraceIbg;

    /// <summary>Upstream's <c>no_build_generations</c>.</summary>
    internal int NoBuildGenerations;
}

/// <summary>
/// Deciding the least that needs to be built, and in what order, to arrive at a working
/// version of a copy (upstream's <c>IncrementalBuild::</c>).
/// </summary>
public static class IncrementalBuild
{
    /// <summary>We will need all your build dependencies too.</summary>
    public const int BuildDependenciesMatterGb = 1;

    /// <summary>We will need all your use dependencies too.</summary>
    public const int UseDependenciesMatterGb = 2;

    /// <summary>Don't be incremental: trust nothing, rebuild everything.</summary>
    public const int IgnoreTimestampsGb = 4;

    /// <summary>Don't be incremental, for one generation only.</summary>
    public const int ForOneGenerationIgnoreTimestampsGb = 8;

    // ------------------------------------------------------------------------
    // Timestamps

    /// <summary>
    /// The time since which what a vertex represents has been up to date: for a file, or
    /// a copy which is a file, the file's timestamp; for a copy which is a directory, the
    /// latest timestamp of its build dependencies.
    /// </summary>
    public static long Timestamp(FoundationModule f, BuildVertex V)
    {
        switch (V.Type)
        {
            case Graphs.FileVertexType:
                return Filenames.Timestamp(f, V.AsFile!);
            case Graphs.CopyVertexType:
                if (V.AsCopy!.LocationIfFile is not null) return Filenames.Timestamp(f, V.AsCopy.LocationIfFile);
                return TimeOfLatestBuildDependency(f, V);
            default:
                return Platform.NeverTime;
        }
    }

    /// <summary>1 if t1 is later, -1 if t2 is later, 0 if they are identical: the never-time is before all others.</summary>
    public static int TimeCmp(long t1, long t2)
    {
        if (t1 == Platform.NeverTime)
        {
            if (t2 == Platform.NeverTime) return 0;
            return -1;
        }
        if (t2 == Platform.NeverTime) return 1;
        if (t1 == t2) return 0;
        if (t1 - t2 > 0) return 1;
        return -1;
    }

    public static long TimeOfLatestBuildDependency(FoundationModule f, BuildVertex V)
    {
        var latest = Platform.NeverTime;
        foreach (var W in V.BuildEdges)
        {
            var t = Timestamp(f, W);
            if (TimeCmp(t, latest) > 0) latest = t;
        }
        return latest;
    }

    public static long TimeOfLatestUseDependency(FoundationModule f, BuildVertex V)
    {
        var latest = Platform.NeverTime;
        foreach (var W in V.UseEdges)
        {
            var t = Timestamp(f, W);
            if (TimeCmp(t, latest) > 0) latest = t;
        }
        return latest;
    }

    // ------------------------------------------------------------------------
    // Build process

    public static bool Build(SupervisorModule s, TextStream? OUT, BuildVertex V, BuildMethodology meth) =>
        BeginRecursion(s, OUT, BuildDependenciesMatterGb, V, meth);

    public static bool Rebuild(SupervisorModule s, TextStream? OUT, BuildVertex V, BuildMethodology meth) =>
        BeginRecursion(s, OUT, BuildDependenciesMatterGb + IgnoreTimestampsGb, V, meth);

    /// <summary>Called when <c>-build-trace</c> is set at the command line.</summary>
    public static void EnableTrace(SupervisorModule s) => s.TraceIbg = true;

    public static bool BeginRecursion(SupervisorModule s, TextStream? OUT, int gb, BuildVertex V, BuildMethodology BM)
    {
        var f = s.Foundation;
        var changes = 0;
        TextStream? T = null;
        if (s.TraceIbg) T = f.StdOut;
        s.NoBuildGenerations++;
        f.WriteTo(T, "Incremental build %d:\n", s.NoBuildGenerations);
        var rv = Recurse(s, OUT, T, gb, V, BM, ref changes, s.NoBuildGenerations, Supervisor.SharedNestList(s));
        f.WriteTo(T, "%d change(s)\n", changes);
        return rv;
    }

    public static bool Recurse(SupervisorModule s, TextStream? OUT, TextStream? T, int gb, BuildVertex V,
        BuildMethodology BM, ref int changes, int generation, List<InbuildNest>? searchList)
    {
        var f = s.Foundation;
        if (T is not null)
        {
            f.WriteTo(T, "Visit %c%c%c: ",
                (gb & BuildDependenciesMatterGb) != 0 ? 'b' : '.',
                (gb & UseDependenciesMatterGb) != 0 ? 'u' : '.',
                (gb & IgnoreTimestampsGb) != 0 ? 'i' : '.');
            Graphs.Describe(s, T, V, false);
        }

        if (V.LastBuiltInGeneration == generation) return V.BuildResult;
        var rv = true;

        // Build this node if necessary, setting rv to its success or failure
        if (V.AsCopy is not null)
        {
            var proj = Projects.FromCopy(V.AsCopy);
            if (proj is not null) searchList = Projects.NestList(proj);
        }

        if (T is not null) Streams.Indent(T);
        if ((gb & BuildDependenciesMatterGb) != 0)
        {
            // Build the build dependencies of the node: building V is a use of what it needs
            var b = gb | UseDependenciesMatterGb;
            if ((b & ForOneGenerationIgnoreTimestampsGb) != 0) b -= ForOneGenerationIgnoreTimestampsGb;
            if (V.AlwaysBuildDependencies) b |= ForOneGenerationIgnoreTimestampsGb;
            foreach (var W in V.BuildEdges)
                if (rv)
                    rv = Recurse(s, OUT, T, b, W, BM, ref changes, generation, searchList);
        }
        if ((gb & UseDependenciesMatterGb) != 0)
        {
            // Build the use dependencies of the node
            var b = gb | UseDependenciesMatterGb;
            if ((b & ForOneGenerationIgnoreTimestampsGb) != 0) b -= ForOneGenerationIgnoreTimestampsGb;
            foreach (var W in V.UseEdges)
                if (rv)
                    rv = Recurse(s, OUT, T, b | UseDependenciesMatterGb, W, BM, ref changes, generation, searchList);
        }
        if (T is not null) Streams.Outdent(T);
        if (rv && Graphs.CanBeBuilt(V)) rv = BuildTheNodeItself(s, T, gb, V, BM, ref changes, searchList);

        V.BuildResult = rv;
        V.LastBuiltInGeneration = generation;
        return rv;
    }

    // Quiddity: runs sharing a process (as in a language server, or the tests) may build
    // the same node at once, such as a kit which neither finds compiled. Deciding whether
    // a node needs building, and building it, is therefore done while holding a lock for
    // the place it is built: a run which waits then finds the node up to date.
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, object> NodeLocks =
        new(OperatingSystem.IsLinux() ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase);

    /// <summary>The lock for building a node: one per place in the file system, shared by every run in the process.</summary>
    private static object NodeLock(FoundationModule f, BuildVertex V)
    {
        var place = V.AsFile is not null ? f.HostPath(V.AsFile)
            : V.AsCopy?.LocationIfPath is { } P ? f.HostPath(P)
            : V.AsCopy?.LocationIfFile is { } F ? f.HostPath(F)
            : null;
        if (place is null) return V;
        try
        {
            place = Path.GetFullPath(place);
        }
        catch (Exception e) when (e is ArgumentException or NotSupportedException or PathTooLongException)
        {
        }
        return NodeLocks.GetOrAdd(place, static _ => new object());
    }

    /// <summary>
    /// The node locks which this run holds. A run can build a node by running a tool which
    /// builds the same node again (<c>inbuild -build</c> running the compiler, say), on a
    /// thread of its own; the locks pass to such threads, so that the tool does not wait
    /// for the run which is waiting for it.
    /// </summary>
    private static readonly AsyncLocal<System.Collections.Immutable.ImmutableHashSet<object>?> HeldNodeLocks = new();

    private static bool BuildTheNodeItself(SupervisorModule s, TextStream? T, int gb, BuildVertex V,
        BuildMethodology BM, ref int changes, List<InbuildNest>? searchList)
    {
        s.Foundation.ThrowIfCancelled();
        var key = NodeLock(s.Foundation, V);
        var held = HeldNodeLocks.Value ?? System.Collections.Immutable.ImmutableHashSet<object>.Empty;
        if (held.Contains(key)) return BuildTheNodeItselfLocked(s, T, gb, V, BM, ref changes, searchList);
        lock (key)
        {
            HeldNodeLocks.Value = held.Add(key);
            try
            {
                return BuildTheNodeItselfLocked(s, T, gb, V, BM, ref changes, searchList);
            }
            finally
            {
                HeldNodeLocks.Value = held;
            }
        }
    }

    private static bool BuildTheNodeItselfLocked(SupervisorModule s, TextStream? T, int gb, BuildVertex V,
        BuildMethodology BM, ref int changes, List<InbuildNest>? searchList)
    {
        var f = s.Foundation;
        var rv = true;
        var needsBuilding = false;
        if ((gb & IgnoreTimestampsGb) != 0 || (gb & ForOneGenerationIgnoreTimestampsGb) != 0 || V.AlwaysBuildThis)
        {
            f.WriteTo(T, "Ignoring timestamps and simply building: ");
            Graphs.Describe(s, T, V, false);
            needsBuilding = true;
        }
        else
        {
            if (V.NeverBuildThis)
            {
                f.WriteTo(T, "Ignoring timestamps and simply trusting: ");
                Graphs.Describe(s, T, V, false);
            }
            else
            {
                // Decide based on timestamps: equal timestamps force rebuilding
                var lastUpToDateAt = Timestamp(s.Foundation, V);
                if (lastUpToDateAt == Platform.NeverTime)
                {
                    needsBuilding = true;
                }
                else
                {
                    if (T is not null) f.WriteTo(T, "Last built at: %s\n", CTime(lastUpToDateAt));
                    if ((gb & BuildDependenciesMatterGb) != 0)
                    {
                        var t = TimeOfLatestBuildDependency(s.Foundation, V);
                        if (T is not null) f.WriteTo(T, "Most recent build dependency: %s\n", CTime(t));
                        if (TimeCmp(t, lastUpToDateAt) >= 0) needsBuilding = true;
                    }
                    if ((gb & UseDependenciesMatterGb) != 0)
                    {
                        var t = TimeOfLatestUseDependency(s.Foundation, V);
                        if (T is not null) f.WriteTo(T, "Most recent use dependency: %s\n", CTime(t));
                        if (TimeCmp(t, lastUpToDateAt) >= 0) needsBuilding = true;
                    }
                }
            }
        }

        if (needsBuilding)
        {
            if (T is not null)
            {
                f.WriteTo(T, "Build: ");
                Graphs.Describe(s, T, V, false);
            }
            changes++;
            rv = BuildScripts.Execute(V, V.Script, BM, searchList);
        }
        else
        {
            if (T is not null) f.WriteTo(T, "No build\n");
        }
        return rv;
    }

    /// <summary>
    /// The C library's <c>ctime</c>: the local time, as in <c>Thu Jun 13 15:51:39 2024</c>,
    /// followed by a newline.
    /// </summary>
    public static string CTime(long t)
    {
        var d = DateTimeOffset.FromUnixTimeSeconds(t).ToLocalTime();
        var c = CultureInfo.InvariantCulture;
        return string.Format(c, "{0} {1}{2,3} {3:00}:{4:00}:{5:00} {6}\n",
            d.ToString("ddd", c), d.ToString("MMM", c), d.Day, d.Hour, d.Minute, d.Second, d.Year);
    }
}
