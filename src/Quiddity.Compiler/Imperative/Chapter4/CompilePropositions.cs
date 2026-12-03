// Ported from Inform 7, imperative module: Chapter 4/Compile Propositions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public static partial class CompilePropositions
{
    public static void ToTestAsCondition(CompilerModule cm, ParseNode? v, PcalcProp? prop) =>
        throw Seam.NotPorted("CompilePropositions__to_test_as_condition");

    public static void ToTestSegment(CompilerModule cm, PcalcProp? prop, PcalcProp? fromAtom, PcalcProp? toAtom) =>
        throw Seam.NotPorted("CompilePropositions__to_test_segment");

    public static void ToTestIfVariableMatches(CompilerModule cm, ParseNode? v, ParseNode? desc) =>
        throw Seam.NotPorted("CompilePropositions__to_test_if_variable_matches");

    public static void ToMakeTrue(CompilerModule cm, PcalcProp? prop) =>
        throw Seam.NotPorted("CompilePropositions__to_make_true");

    public static void ToMakeTrueAbout(CompilerModule cm, PcalcProp? prop, ParseNode? t) =>
        throw Seam.NotPorted("CompilePropositions__to_make_true_about");

    public static void ToNumberOfMatches(CompilerModule cm, ParseNode? desc) =>
        throw Seam.NotPorted("CompilePropositions__to_number_of_matches");

    public static void ToListOfMatches(CompilerModule cm, ParseNode? desc, Kind? K) =>
        throw Seam.NotPorted("CompilePropositions__to_list_of_matches");

    public static void ToRandomMatch(CompilerModule cm, ParseNode? desc) =>
        throw Seam.NotPorted("CompilePropositions__to_random_match");

    public static void ToTotalOfMatches(CompilerModule cm, Property? prn, ParseNode? desc) =>
        throw Seam.NotPorted("CompilePropositions__to_total_of_matches");

    public static void ToExtremalMatch(CompilerModule cm, ParseNode? desc, Property? prn, int sign) =>
        throw Seam.NotPorted("CompilePropositions__to_extremal_match");

    public static void ToTestIfMatches(CompilerModule cm, ParseNode? @in, ParseNode? desc) =>
        throw Seam.NotPorted("CompilePropositions__to_test_if_matches");

    public static void VerifyDescriptive(CompilerModule cm, PcalcProp? prop, string? billing, ParseNode? constructor) =>
        throw Seam.NotPorted("CompilePropositions__verify_descriptive");
}
