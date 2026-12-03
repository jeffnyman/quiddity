// Ported from Inform 7, knowledge module: Chapter 3/Either-Or Properties.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>either_or_property_data</c>.</summary>
public sealed class EitherOrPropertyData : Allocated
{
    public Property? Negation;
    public int IsDefault;
    public ParseNode? WhereNegated;
    public Adjective? AsAdjective;
    public CommandGrammar? EoParsingGrammar; // conditional upstream
}

public static partial class EitherOrProperties
{
    public static EitherOrPropertyData? NewEoData(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("EitherOrProperties__new_eo_data");

    public static Property? Obtain(CompilerModule cm, Wording W, InferenceSubject? subj) =>
        throw Seam.NotPorted("EitherOrProperties__obtain");

    public static Property? NewNameless(CompilerModule cm, TextStream? identifierText) =>
        throw Seam.NotPorted("EitherOrProperties__new_nameless");

    public static void MakePair(CompilerModule cm, Property? prn, Property? neg) =>
        throw Seam.NotPorted("EitherOrProperties__make_pair");

    public static void VetUseAsNonDefaultProperty(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("EitherOrProperties__vet_use_as_non_default_property");

    public static Property? GetNegation(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("EitherOrProperties__get_negation");

    public static CommandGrammar? GetParsingGrammar(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("EitherOrProperties__get_parsing_grammar");

    public static void SetParsingGrammar(CompilerModule cm, Property? prn, CommandGrammar? cg) =>
        throw Seam.NotPorted("EitherOrProperties__set_parsing_grammar");

    public static Adjective? AsAdjective(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("EitherOrProperties__as_adjective");

    public static void Assert(CompilerModule cm, Property? prn, InferenceSubject? owner, int parity, int certainty) =>
        throw Seam.NotPorted("EitherOrProperties__assert");
}
