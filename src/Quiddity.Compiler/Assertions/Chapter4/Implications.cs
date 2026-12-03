// Ported from Inform 7, assertions module: Chapter 4/Implications.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>implication</c>.</summary>
public sealed class Implication : Allocated
{
    public PcalcProp? IfProposition;
    public ParseNode? ThenPn;
    public ParseNode? WhereDeclared;
    public int ImpliedLikelihood;
}

/// <summary>Upstream's <c>possession_marker</c>.</summary>
public sealed class PossessionMarker
{
    public int Possessed;
    public int PossessionCertainty;
}

public static partial class AssertionsImplications
{
    public static void New(CompilerModule cm, ParseNode? px, ParseNode? py) =>
        throw Seam.NotPorted("Assertions__Implications__new");

    public static void ConsiderAll(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("Assertions__Implications__consider_all");

    public static void SetPossessedFlags(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("Assertions__Implications__set_possessed_flags");

    public static int CheckImplicationsOf(CompilerModule cm, InferenceSubject? domain, InferenceSubject? candidate) =>
        throw Seam.NotPorted("Assertions__Implications__check_implications_of");
}
