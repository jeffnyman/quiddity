// Ported from Inform 7, runtime module: Chapter 2/Kind Declarations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>cached_kind_declaration</c>.</summary>
public sealed class CachedKindDeclaration : Allocated
{
    public Kind? NotedKind;
    public InterName? NotedIname;
}

public sealed partial class RuntimeModule
{
    public int NoKindsOfObject = 1; // no_kinds_of_object
}

public static partial class RTKindDeclarations
{
    public static int BaseRepresentedInInter(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindDeclarations__base_represented_in_Inter");

    public static Noun? Register(CompilerModule cm, Kind? K, Kind? super, Wording W, object? data) =>
        throw Seam.NotPorted("RTKindDeclarations__register");

    public static InterName? Iname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindDeclarations__iname");

    public static InterName? CreateIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindDeclarations__create_iname");

    public static void DeclareBaseKinds(CompilerModule cm) =>
        throw Seam.NotPorted("RTKindDeclarations__declare_base_kinds");

    public static void DeclareBaseKind(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindDeclarations__declare_base_kind");

    public static void DeclareConstructedKind(CompilerModule cm, CachedKindDeclaration? dec) =>
        throw Seam.NotPorted("RTKindDeclarations__declare_constructed_kind");
}
