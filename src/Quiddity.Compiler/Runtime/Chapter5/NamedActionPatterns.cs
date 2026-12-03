// Ported from Inform 7, runtime module: Chapter 5/Named Action Patterns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>nap_compilation_data</c>.</summary>
public sealed class NapCompilationData
{
    public PackageRequest? NapPackage;
    public InterName? TestFnIname;
    public ParseNode? WhereCreated;
}

public static partial class RTNamedActionPatterns
{
    public static NapCompilationData? New(CompilerModule cm, NamedActionPattern? nap) =>
        throw Seam.NotPorted("RTNamedActionPatterns__new");

    public static PackageRequest? Package(CompilerModule cm, NamedActionPattern? nap) =>
        throw Seam.NotPorted("RTNamedActionPatterns__package");

    public static InterName? TestFnIname(CompilerModule cm, NamedActionPattern? nap) =>
        throw Seam.NotPorted("RTNamedActionPatterns__test_fn_iname");

    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTNamedActionPatterns__compile");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTNamedActionPatterns__compilation_agent");
}
