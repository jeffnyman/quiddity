// Ported from Inform 7, runtime module: Chapter 4/Enclosures.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class Enclosures
{
    public static InterName? NewIname(CompilerModule cm, int hap, int hl)
    {
        var PR = HierarchyLocations.AttachNewPackage(
            Emit.Tree(cm), null, Emit.CurrentEnclosure(cm), hap);
        return Hierarchy.MakeInameIn(cm, hl, PR);
    }

    public static InterName? NewSmallBlockForConstant(CompilerModule cm) =>
        NewIname(cm, RuntimeModule.BlockConstantsHap, RuntimeModule.BlockConstantHl);
}
