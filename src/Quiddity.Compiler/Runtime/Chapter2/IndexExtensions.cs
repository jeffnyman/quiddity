// Ported from Inform 7, runtime module: Chapter 2/Index Extensions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class IndexExtensions
{
    public static void DocumentInDetail(CompilerModule cm, TextStream? OUT, InformExtension? E) =>
        throw Seam.NotPorted("IndexExtensions__document_in_detail");

    public static int DocumentHeadword(CompilerModule cm, TextStream? OUT, int kc, InformExtension? E, string? parHeading, TextStream? category, Wording W) =>
        throw Seam.NotPorted("IndexExtensions__document_headword");
}
