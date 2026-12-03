// Ported from Inform 7, assertions module: Chapter 8/Adjectives by Inter Function.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public AdjectiveMeaningFamily? InterRoutineAmf; // inter_routine_amf
}

public sealed partial class AssertionsNonterminals
{
    private int Inform6RoutineAdjectiveDefinitionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("inform6_routine_adjective_definition_NTMC");
}

public static partial class AdjectivesByInterFunction
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("AdjectivesByInterFunction__start");

    public static int IsByInterFunction(CompilerModule cm, AdjectiveMeaning? am) =>
        throw Seam.NotPorted("AdjectivesByInterFunction__is_by_Inter_function");

    public static int ClaimDefinition(CompilerModule cm, AdjectiveMeaningFamily? f, ref AdjectiveMeaning? result, ParseNode? q, int sense, Wording AW, Wording DNW, Wording CONW, Wording CALLW) =>
        throw Seam.NotPorted("AdjectivesByInterFunction__claim_definition");
}
