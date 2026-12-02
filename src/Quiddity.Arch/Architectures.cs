// Ported from Inform 7, arch module: Chapter 2/Architectures.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Arch;

/// <summary>
/// A choice of how to use Inter code, such as with 32-bit integers and debugging
/// enabled (upstream's <c>inter_architecture</c>).
/// </summary>
public sealed class InterArchitecture
{
    /// <summary>Such as <c>32d</c>.</summary>
    public required TextStream Shorthand { get; init; }

    public bool SixteenBit { get; init; }

    public bool DebugEnabled { get; init; }
}

/// <summary>The four Inter architectures, in creation order.</summary>
public sealed class Architectures
{
    private readonly List<InterArchitecture> all = [];

    internal Architectures(ArchModule arch)
    {
    }

    /// <summary>Every architecture, in creation order (upstream's <c>LOOP_OVER</c>).</summary>
    public IReadOnlyList<InterArchitecture> All => all;

    public InterArchitecture New(TextStream code, bool s, bool d)
    {
        var a = new InterArchitecture { Shorthand = Str.Duplicate(code), SixteenBit = s, DebugEnabled = d };
        all.Add(a);
        return a;
    }

    /// <summary>Called when the module starts up; no other architectures are ever made.</summary>
    internal void Create()
    {
        New(Str.Literal("16"), true, false);
        New(Str.Literal("16d"), true, true);
        New(Str.Literal("32"), false, false);
        New(Str.Literal("32d"), false, true);
    }

    /// <summary>The leafname under which a kit's binary Inter for this architecture is stored.</summary>
    public static Filename CanonicalBinary(FoundationModule f, Pathname? p, InterArchitecture? a)
    {
        if (a is null) throw new InternalErrorException("no arch");
        var leafname = Str.New();
        f.WriteTo(leafname, "arch-%S.interb", a.Shorthand);
        return Filenames.In(p, leafname);
    }

    /// <summary>The leafname under which a kit's textual Inter for this architecture is stored.</summary>
    public static Filename CanonicalTextual(FoundationModule f, Pathname? p, InterArchitecture? a)
    {
        if (a is null) throw new InternalErrorException("no arch");
        var leafname = Str.New();
        f.WriteTo(leafname, "arch-%S.intert", a.Shorthand);
        return Filenames.In(p, leafname);
    }

    public static TextStream? ToCodename(InterArchitecture? a) => a?.Shorthand;

    public InterArchitecture? FromCodename(TextStream? name)
    {
        foreach (var a in all)
            if (Str.EqInsensitive(a.Shorthand, name))
                return a;
        return null;
    }

    public InterArchitecture? FromCodenameWithHint(TextStream? name, bool? debug)
    {
        var a = FromCodename(name);
        // Upstream tests the hint for truth and then for equality with TRUE, so a
        // "not applicable" hint behaves as no hint.
        if (a is not null && debug == true)
            foreach (var b in all)
                if (b.SixteenBit == a.SixteenBit && b.DebugEnabled)
                    return b;
        return a;
    }

    public static bool Is16Bit(InterArchitecture? a)
    {
        if (a is null) throw new InternalErrorException("no arch");
        return a.SixteenBit;
    }

    public static bool DebugEnabled(InterArchitecture? a)
    {
        if (a is null) throw new InternalErrorException("no arch");
        return a.DebugEnabled;
    }
}
