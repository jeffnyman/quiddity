// Ported from Inform 7, runtime module: Chapter 5/Scene Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class RTScenes
{
    public static void CompileExtra(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("RTScenes__compile_extra");

    public static void ChangeCompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTScenes__change_compilation_agent");

    public static void TestSceneEnd(CompilerModule cm, Scene? sc, int end, InterSymbol? chS) =>
        throw Seam.NotPorted("RTScenes__test_scene_end");

    public static void CompileSceneEnd(CompilerModule cm, Scene? sc, int end) =>
        throw Seam.NotPorted("RTScenes__compile_scene_end");

    public static void CompileSceneEndR(CompilerModule cm, Scene? sc, int end) =>
        throw Seam.NotPorted("RTScenes__compile_scene_end_r");

    public static void StatusCompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTScenes__status_compilation_agent");

    public static void CompileDuringClause(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("RTScenes__compile_during_clause");
}
