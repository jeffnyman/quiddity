// Ported from Inform 7, core module: Chapter 1/Core Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

public sealed partial class CoreModule
{
    public const int TaskQueueDa = 28; // TASK_QUEUE_DA
    public const int InterDa = 29; // INTER_DA
    public const int InformInterDa = 30; // INFORM_INTER_DA

    public CompilerFeature? NamingFeature; // naming_feature
    public CompilerFeature? CountingFeature; // counting_feature
}

public sealed partial class CoreModule
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("CoreModule__start");

    public static void End(CompilerModule cm) =>
        throw Seam.NotPorted("CoreModule__end");

    public static void Writer(CompilerModule cm, TextStream? OUT, string? formatString, int wn) =>
        throw Seam.NotPorted("CoreModule__writer");
}
