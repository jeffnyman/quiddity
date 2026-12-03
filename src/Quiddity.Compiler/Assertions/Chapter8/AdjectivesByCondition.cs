// Ported from Inform 7, assertions module: Chapter 8/Adjectives by Condition.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public AdjectiveMeaningFamily? ConditionAmf; // condition_amf
}

public static partial class AdjectivesByCondition
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("AdjectivesByCondition__start");

    public static int ClaimDefinition(CompilerModule cm, AdjectiveMeaningFamily? f, ref AdjectiveMeaning? result, ParseNode? q, int sense, Wording AW, Wording DNW, Wording CONW, Wording CALLW) =>
        throw Seam.NotPorted("AdjectivesByCondition__claim_definition");
}
