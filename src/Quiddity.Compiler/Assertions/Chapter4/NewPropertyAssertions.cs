// Ported from Inform 7, assertions module: Chapter 4/New Property Assertions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public static partial class NewPropertyAssertions
{
    public static Property? RecursivelyDeclare(CompilerModule cm, ParseNode? ownerRef, ParseNode? p) =>
        throw Seam.NotPorted("NewPropertyAssertions__recursively_declare");

    public static void RecursivelyCall(CompilerModule cm, ParseNode? ownerRef, ParseNode? kindRef, ParseNode? prnRef) =>
        throw Seam.NotPorted("NewPropertyAssertions__recursively_call");
}
