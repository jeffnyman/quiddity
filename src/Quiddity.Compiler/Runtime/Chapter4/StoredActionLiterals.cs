// Ported from Inform 7, runtime module: Chapter 4/Stored Action Literals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class StoredActionLiterals
{
    public static InterName? Default(CompilerModule cm) =>
        throw Seam.NotPorted("StoredActionLiterals__default");

    public static InterName? SmallBlock(CompilerModule cm, ExplicitAction? ea) =>
        throw Seam.NotPorted("StoredActionLiterals__small_block");
}
