// Ported from Inform 7, imperative module: Chapter 2/Compile Rvalues.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>cached_understanding</c>.</summary>
public sealed class CachedUnderstanding : Allocated
{
    public Wording UnderstandingText;
    public InterName? CuIname;
}

public static partial class CompileRvalues
{
    public static void Compile(CompilerModule cm, ValueHolster? VH, ParseNode? value) =>
        throw Seam.NotPorted("CompileRvalues__compile");

    public static int ActionKinds(CompilerModule cm, ValueHolster? VH, Kind? K, ParseNode? value) =>
        throw Seam.NotPorted("CompileRvalues__action_kinds");

    public static void Text(CompilerModule cm, ValueHolster? VH, ParseNode? str) =>
        throw Seam.NotPorted("CompileRvalues__text");

    public static InterPair CompileUnderstanding(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("CompileRvalues__compile_understanding");

    public static void CompileExplicitAction(CompilerModule cm, ExplicitAction? ea, int asValue) =>
        throw Seam.NotPorted("CompileRvalues__compile_explicit_action");

    public static void CompileEaParameter(CompilerModule cm, ParseNode? term, Kind? requiredKind) =>
        throw Seam.NotPorted("CompileRvalues__compile_ea_parameter");
}
