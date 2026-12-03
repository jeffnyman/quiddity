// Ported from Inform 7, runtime module: Chapter 5/Multimedia.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class RTMultimedia
{
    public static void CompileFiles(CompilerModule cm) =>
        throw Seam.NotPorted("RTMultimedia__compile_files");

    public static void CompileInternalFiles(CompilerModule cm) =>
        throw Seam.NotPorted("RTMultimedia__compile_internal_files");

    public static void CompileFigures(CompilerModule cm) =>
        throw Seam.NotPorted("RTMultimedia__compile_figures");

    public static void CompileSounds(CompilerModule cm) =>
        throw Seam.NotPorted("RTMultimedia__compile_sounds");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTMultimedia__compilation_agent");

    public static void InternalCompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTMultimedia__internal_compilation_agent");
}
