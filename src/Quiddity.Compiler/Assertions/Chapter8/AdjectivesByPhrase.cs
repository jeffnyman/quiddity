// Ported from Inform 7, assertions module: Chapter 8/Adjectives by Phrase.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public AdjectiveMeaningFamily? PhraseAmf; // phrase_amf
}

public static partial class AdjectivesByPhrase
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("AdjectivesByPhrase__start");

    public static int IsDefinedByPhrase(CompilerModule cm, AdjectiveMeaning? am) =>
        throw Seam.NotPorted("AdjectivesByPhrase__is_defined_by_phrase");

    public static void DefineAdjectiveByPhrase(CompilerModule cm, ParseNode? p, IdBody? idb, ref Wording CW, ref Kind? K) =>
        throw Seam.NotPorted("AdjectivesByPhrase__define_adjective_by_phrase");

    public static int ClaimDefinition(CompilerModule cm, AdjectiveMeaningFamily? f, ref AdjectiveMeaning? result, ParseNode? q, int sense, Wording AW, Wording DNW, Wording CONW, Wording CALLW) =>
        throw Seam.NotPorted("AdjectivesByPhrase__claim_definition");
}
