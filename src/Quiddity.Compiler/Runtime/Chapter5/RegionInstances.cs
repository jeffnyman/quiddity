// Ported from Inform 7, runtime module: Chapter 5/Region Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class RTRegionInstances
{
    public static InterName? FoundInIname(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("RTRegionInstances__found_in_iname");

    public static void CompileExtra(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("RTRegionInstances__compile_extra");
}
