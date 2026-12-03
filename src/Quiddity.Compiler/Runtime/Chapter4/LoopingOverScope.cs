// Ported from Inform 7, runtime module: Chapter 4/Looping Over Scope.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>loop_over_scope</c>.</summary>
public sealed class LoopOverScope : Allocated
{
    public ParseNode? WhatToFind;
    public InterName? LosIname;
}

public static partial class LoopingOverScope
{
    public static LoopOverScope? New(CompilerModule cm, ParseNode? what) =>
        throw Seam.NotPorted("LoopingOverScope__new");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("LoopingOverScope__compilation_agent");
}
