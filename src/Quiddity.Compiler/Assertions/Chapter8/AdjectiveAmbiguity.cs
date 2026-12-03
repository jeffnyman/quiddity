// Ported from Inform 7, assertions module: Chapter 8/Adjective Ambiguity.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>adjective_meaning_data</c>.</summary>
public sealed class AdjectiveMeaningData
{
    public List<AdjectiveMeaning>? InDefnOrder;
    public List<AdjectiveMeaning>? InPrecedenceOrder;
}

public static partial class AdjectiveAmbiguity
{
    public static void NewSet(CompilerModule cm, Adjective? adj) =>
        throw Seam.NotPorted("AdjectiveAmbiguity__new_set");

    public static Adjective? AddMeaningToAdjective(CompilerModule cm, AdjectiveMeaning? am, Adjective? adj) =>
        throw Seam.NotPorted("AdjectiveAmbiguity__add_meaning_to_adjective");

    public static void Log(CompilerModule cm, Adjective? adj) =>
        throw Seam.NotPorted("AdjectiveAmbiguity__log");

    public static int CanBeAppliedTo(CompilerModule cm, Adjective? adj, Kind? K) =>
        throw Seam.NotPorted("AdjectiveAmbiguity__can_be_applied_to");

    public static Instance? HasEnumerativeMeaning(CompilerModule cm, Adjective? adj) =>
        throw Seam.NotPorted("AdjectiveAmbiguity__has_enumerative_meaning");

    public static Property? HasEitherOrPropertyMeaning(CompilerModule cm, Adjective? adj, ref int sense) =>
        throw Seam.NotPorted("AdjectiveAmbiguity__has_either_or_property_meaning");

    public static AdjectiveMeaning? FirstMeaning(CompilerModule cm, Adjective? adj) =>
        throw Seam.NotPorted("AdjectiveAmbiguity__first_meaning");

    public static void Sort(CompilerModule cm, Adjective? adj) =>
        throw Seam.NotPorted("AdjectiveAmbiguity__sort");

    public static int Cmp(CompilerModule cm, AdjectiveMeaning? am1, AdjectiveMeaning? am2) =>
        throw Seam.NotPorted("AdjectiveAmbiguity__cmp");

    public static int Assert(CompilerModule cm, Adjective? adj, Kind? kindDomain, InferenceSubject? infsToAssertOn, ParseNode? valToAssertOn, int parity) =>
        throw Seam.NotPorted("AdjectiveAmbiguity__assert");

    public static I6Schema? SchemaForTask(CompilerModule cm, Adjective? adj, Kind? kindDomain, int T) =>
        throw Seam.NotPorted("AdjectiveAmbiguity__schema_for_task");
}
