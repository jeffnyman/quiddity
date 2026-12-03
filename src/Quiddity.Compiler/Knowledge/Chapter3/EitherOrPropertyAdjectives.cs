// Ported from Inform 7, knowledge module: Chapter 3/Either-Or Property Adjectives.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public AdjectiveMeaningFamily? EitherOrPropertyAmf; // either_or_property_amf
}

public static partial class EitherOrPropertyAdjectives
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("EitherOrPropertyAdjectives__start");

    public static int Is(CompilerModule cm, AdjectiveMeaning? am) =>
        throw Seam.NotPorted("EitherOrPropertyAdjectives__is");

    public static void CreateForProperty(CompilerModule cm, Property? prn, Wording W, Kind? K) =>
        throw Seam.NotPorted("EitherOrPropertyAdjectives__create_for_property");

    public static int Assert(CompilerModule cm, AdjectiveMeaningFamily? f, AdjectiveMeaning? am, InferenceSubject? infsToAssertOn, int parity) =>
        throw Seam.NotPorted("EitherOrPropertyAdjectives__assert");

    public static void PrepareSchemas(CompilerModule cm, AdjectiveMeaningFamily? family, AdjectiveMeaning? am, int T) =>
        throw Seam.NotPorted("EitherOrPropertyAdjectives__prepare_schemas");

    public static int Index(CompilerModule cm, AdjectiveMeaningFamily? f, TextStream? OUT, AdjectiveMeaning? am) =>
        throw Seam.NotPorted("EitherOrPropertyAdjectives__index");
}
