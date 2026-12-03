// Ported from Inform 7, runtime module: Chapter 4/Text Literals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public sealed partial class RuntimeModule
{
    public int WnQuoteSuppressed = -1; // wn_quote_suppressed
}

public static partial class TextLiterals
{
    public static InterName? SmallBlock(CompilerModule cm, InterName? content) =>
        throw Seam.NotPorted("TextLiterals__small_block");

    public static void CompileSBArray(CompilerModule cm, InterName? at, InterName? content, int perishable) =>
        throw Seam.NotPorted("TextLiterals__compile_SB_array");

    public static InterName? LongBlock(CompilerModule cm, InterName? at, TextStream? whatever) =>
        throw Seam.NotPorted("TextLiterals__long_block");

    public static InterName? DefaultText(CompilerModule cm) =>
        throw Seam.NotPorted("TextLiterals__default_text");

    public static void SuppressQuoteExpansion(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("TextLiterals__suppress_quote_expansion");

    public static int SuppressingOn(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("TextLiterals__suppressing_on");

    public static InterName? ToValue(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("TextLiterals__to_value");

    public static InterName? ToValueUnescaped(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("TextLiterals__to_value_unescaped");

    public static InterName? ToValueInner(CompilerModule cm, Wording W, int unesc) =>
        throw Seam.NotPorted("TextLiterals__to_value_inner");
}
