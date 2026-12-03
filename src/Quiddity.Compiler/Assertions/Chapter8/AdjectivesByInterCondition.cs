// Ported from Inform 7, assertions module: Chapter 8/Adjectives by Inter Condition.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public AdjectiveMeaningFamily? InterConditionAmf; // inter_condition_amf
}

public sealed partial class AssertionsNonterminals
{
    private int Inform6ConditionAdjectiveDefinitionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("inform6_condition_adjective_definition_NTMC");
}

public static partial class AdjectivesByInterCondition
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("AdjectivesByInterCondition__start");

    public static int ClaimDefinition(CompilerModule cm, AdjectiveMeaningFamily? f, ref AdjectiveMeaning? result, ParseNode? q, int sense, Wording AW, Wording DNW, Wording CONW, Wording CALLW) =>
        throw Seam.NotPorted("AdjectivesByInterCondition__claim_definition");
}
