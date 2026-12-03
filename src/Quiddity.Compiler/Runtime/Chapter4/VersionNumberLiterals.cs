// Ported from Inform 7, runtime module: Chapter 4/Version Number Literals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class VersionNumberLiterals
{
    public static InterName? Default(CompilerModule cm) =>
        throw Seam.NotPorted("VersionNumberLiterals__default");

    public static InterName? SmallBlock(CompilerModule cm, SemanticVersionNumber V) =>
        throw Seam.NotPorted("VersionNumberLiterals__small_block");
}
