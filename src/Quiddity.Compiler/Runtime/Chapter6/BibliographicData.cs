// Ported from Inform 7, runtime module: Chapter 6/Bibliographic Data.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public sealed partial class RuntimeModule
{
    public int EncodeConstantTextBibliographically; // encode_constant_text_bibliographically
}

public static partial class RTBibliographicData
{
    public static int InBibliographicMode(CompilerModule cm) =>
        throw Seam.NotPorted("RTBibliographicData__in_bibliographic_mode");

    public static void CompileConstants(CompilerModule cm) =>
        throw Seam.NotPorted("RTBibliographicData__compile_constants");

    public static void WriteSerialCode(CompilerModule cm, TextStream? OUT) =>
        throw Seam.NotPorted("RTBibliographicData__write_serial_code");

    public static void IFIDText(CompilerModule cm) =>
        throw Seam.NotPorted("RTBibliographicData__IFID_text");

    public static InterName? IFIDIname(CompilerModule cm) =>
        throw Seam.NotPorted("RTBibliographicData__IFID_iname");

    public static int StoryAuthorGiven(CompilerModule cm) =>
        throw Seam.NotPorted("RTBibliographicData__story_author_given");
}
