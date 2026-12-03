// Ported from Inform 7, runtime module: Chapter 2/Emit Arrays.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>nascent_array</c>.</summary>
public sealed class NascentArray : Allocated
{
    public InterSymbol? ArrayNameSymbol;
    public Kind? EntryKind;
    public uint ArrayForm;
    public int SpaceUsed;
    public int Capacity;
    public InterPair? EntryStorage;
}

public sealed partial class RuntimeModule
{
    public Stack<object>? EmissionArrayStack; // emission_array_stack
}

public static partial class EmitArrays
{
    public static PackagingState BeginWord(CompilerModule cm, InterName? name, Kind? K) =>
        throw Seam.NotPorted("EmitArrays__begin_word");

    public static PackagingState BeginWordByExtent(CompilerModule cm, InterName? name, Kind? K) =>
        throw Seam.NotPorted("EmitArrays__begin_word_by_extent");

    public static PackagingState BeginUnchecked(CompilerModule cm, InterName? name) =>
        throw Seam.NotPorted("EmitArrays__begin_unchecked");

    public static PackagingState BeginByte(CompilerModule cm, InterName? name, Kind? K) =>
        throw Seam.NotPorted("EmitArrays__begin_byte");

    public static PackagingState BeginByteByExtent(CompilerModule cm, InterName? name, Kind? K) =>
        throw Seam.NotPorted("EmitArrays__begin_byte_by_extent");

    public static PackagingState BeginBounded(CompilerModule cm, InterName? name, Kind? K) =>
        throw Seam.NotPorted("EmitArrays__begin_bounded");

    public static PackagingState BeginVerb(CompilerModule cm, InterName? name, Kind? K) =>
        throw Seam.NotPorted("EmitArrays__begin_verb");

    public static PackagingState BeginInline(CompilerModule cm, InterName? name, Kind? K) =>
        throw Seam.NotPorted("EmitArrays__begin_inline");

    public static PackagingState BeginSumConstant(CompilerModule cm, InterName? name, Kind? K) =>
        throw Seam.NotPorted("EmitArrays__begin_sum_constant");

    public static void NumericEntry(CompilerModule cm, uint N) =>
        throw Seam.NotPorted("EmitArrays__numeric_entry");

    public static void InameEntry(CompilerModule cm, InterName? iname) =>
        throw Seam.NotPorted("EmitArrays__iname_entry");

    public static void NullEntry(CompilerModule cm) =>
        throw Seam.NotPorted("EmitArrays__null_entry");

    public static void TextEntry(CompilerModule cm, TextStream? content) =>
        throw Seam.NotPorted("EmitArrays__text_entry");

    public static void DwordEntry(CompilerModule cm, TextStream? content) =>
        throw Seam.NotPorted("EmitArrays__dword_entry");

    public static void PluralDwordEntry(CompilerModule cm, TextStream? content) =>
        throw Seam.NotPorted("EmitArrays__plural_dword_entry");

    public static void GenericEntry(CompilerModule cm, InterPair val) =>
        throw Seam.NotPorted("EmitArrays__generic_entry");

    public static void End(CompilerModule cm, PackagingState save) =>
        throw Seam.NotPorted("EmitArrays__end");

    public static NascentArray? Current(CompilerModule cm) =>
        throw Seam.NotPorted("EmitArrays__current");

    public static NascentArray? PushNew(CompilerModule cm) =>
        throw Seam.NotPorted("EmitArrays__push_new");

    public static NascentArray? Pull(CompilerModule cm) =>
        throw Seam.NotPorted("EmitArrays__pull");

    public static void BeginInner(CompilerModule cm, InterName? N, Kind? K, int @unchecked, uint format) =>
        throw Seam.NotPorted("EmitArrays__begin_inner");

    public static void EntryInner(CompilerModule cm, InterPair val) =>
        throw Seam.NotPorted("EmitArrays__entry_inner");

    public static void EndInner(CompilerModule cm) =>
        throw Seam.NotPorted("EmitArrays__end_inner");
}
