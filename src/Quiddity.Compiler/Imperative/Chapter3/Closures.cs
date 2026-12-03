// Ported from Inform 7, imperative module: Chapter 3/Closures.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>default_closure_request</c>.</summary>
public sealed class DefaultClosureRequest : Allocated
{
    public InterName? ClosureIdentifier;
    public Kind? K;
}

public static partial class Closures
{
    public static InterName? Iname(CompilerModule cm, ConstantPhrase? cphr) =>
        throw Seam.NotPorted("Closures__iname");

    public static void CompileClosures(CompilerModule cm) =>
        throw Seam.NotPorted("Closures__compile_closures");

    public static void CompileDefaultClosure(CompilerModule cm, InterName? closureIdentifier, Kind? K) =>
        throw Seam.NotPorted("Closures__compile_default_closure");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("Closures__compilation_agent");
}
