// Ported from Inform 7, if module: Chapter 2/The Blurb File.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public const int BibliographicTextTruncation = 31; // BIBLIOGRAPHIC_TEXT_TRUNCATION
}

public static partial class BlurbFile
{
    public static void Write(CompilerModule cm, TextStream? OUT, ReleaseInstructions? rel) =>
        throw Seam.NotPorted("BlurbFile__write");

    public static Filename? StoryfileOriginal(CompilerModule cm) =>
        throw Seam.NotPorted("BlurbFile__storyfile_original");

    public static void VisitToQuote(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("BlurbFile__visit_to_quote");

    public static int WriteVarToText(CompilerModule cm, TextStream? OUT, NonlocalVariable? nlv, int mode) =>
        throw Seam.NotPorted("BlurbFile__write_var_to_text");
}
