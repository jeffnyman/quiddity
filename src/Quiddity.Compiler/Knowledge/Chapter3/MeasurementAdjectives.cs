// Ported from Inform 7, knowledge module: Chapter 3/Measurement Adjectives.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public AdjectiveMeaningFamily? MeasurementAmf; // measurement_amf
}

public sealed partial class KnowledgeNonterminals
{
    private int MeasurementAdjectiveDefinitionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("measurement_adjective_definition_NTMC");

    private int MeasurementRangeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("measurement_range_NTMC");
}

public static partial class MeasurementAdjectives
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("MeasurementAdjectives__start");

    public static int ClaimDefinition(CompilerModule cm, AdjectiveMeaningFamily? f, ref AdjectiveMeaning? result, ParseNode? q, int sense, Wording AW, Wording DNW, Wording CONW, Wording CALLW) =>
        throw Seam.NotPorted("MeasurementAdjectives__claim_definition");

    public static int Assert(CompilerModule cm, AdjectiveMeaningFamily? f, AdjectiveMeaning? am, InferenceSubject? infsToAssertOn, int parity) =>
        throw Seam.NotPorted("MeasurementAdjectives__assert");

    public static void PrepareSchemas(CompilerModule cm, AdjectiveMeaningFamily? family, AdjectiveMeaning? am, int T) =>
        throw Seam.NotPorted("MeasurementAdjectives__prepare_schemas");
}
