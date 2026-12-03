// Ported from Inform 7, runtime module: Chapter 6/Phrasebook Index.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public sealed partial class RuntimeNonterminals
{
    private int HeadingWithParenthesisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("heading_with_parenthesis_NTMC");

    private int HeadingNameHyphenatedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("heading_name_hyphenated_NTMC");
}

public static partial class RTPhrasebook
{
    public static void CompileEntries(CompilerModule cm) =>
        throw Seam.NotPorted("RTPhrasebook__compile_entries");

    public static int PhSameDoc(CompilerModule cm, IdBody? p1, IdBody? p2) =>
        throw Seam.NotPorted("RTPhrasebook__ph_same_doc");

    public static void IndexDefinitionArea(CompilerModule cm, TextStream? OUT, Wording W, int showIfUnhyphenated) =>
        throw Seam.NotPorted("RTPhrasebook__index_definition_area");

    public static void IndexTypeData(CompilerModule cm, TextStream? OUT, IdTypeData? idtd, IdBody? idb) =>
        throw Seam.NotPorted("RTPhrasebook__index_type_data");

    public static void WriteRevealBox(CompilerModule cm, TextStream? OUT, IdTypeData? idtd, IdBody? idb) =>
        throw Seam.NotPorted("RTPhrasebook__write_reveal_box");

    public static void IndexPhraseOptions(CompilerModule cm, TextStream? OUT, IdOptionsData? phod) =>
        throw Seam.NotPorted("RTPhrasebook__index_phrase_options");
}
