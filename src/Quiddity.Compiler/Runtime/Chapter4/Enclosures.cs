// Ported from Inform 7, runtime module: Chapter 4/Enclosures.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class Enclosures
{
    public static InterName? NewIname(CompilerModule cm, int hap, int hl) =>
        throw Seam.NotPorted("Enclosures__new_iname");

    public static InterName? NewSmallBlockForConstant(CompilerModule cm) =>
        throw Seam.NotPorted("Enclosures__new_small_block_for_constant");
}
