// Ported from Inform 7, runtime module: Chapter 5/Backdrop Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class RTBackdropInstances
{
    public static InterName? FoundInVal(CompilerModule cm, Instance? I, int many) =>
        throw Seam.NotPorted("RTBackdropInstances__found_in_val");

    public static void CompileExtra(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("RTBackdropInstances__compile_extra");
}
