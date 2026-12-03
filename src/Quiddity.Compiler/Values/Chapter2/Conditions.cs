// Ported from Inform 7, values module: Chapter 2/Conditions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public static partial class Conditions
{
    public static ParseNode? New(CompilerModule cm, TimePeriod? tp) =>
        throw Seam.NotPorted("Conditions__new");

    public static ParseNode? NewLOGICALAND(CompilerModule cm, ParseNode? spec1, ParseNode? spec2) =>
        throw Seam.NotPorted("Conditions__new_LOGICAL_AND");

    public static ParseNode? NewLOGICALOR(CompilerModule cm, ParseNode? spec1, ParseNode? spec2) =>
        throw Seam.NotPorted("Conditions__new_LOGICAL_OR");

    public static ParseNode? Negate(CompilerModule cm, ParseNode? cond) =>
        throw Seam.NotPorted("Conditions__negate");

    public static ParseNode? NewTESTPROPOSITION(CompilerModule cm, PcalcProp? prop) =>
        throw Seam.NotPorted("Conditions__new_TEST_PROPOSITION");

    public static ParseNode? NewTESTPHRASEOPTION(CompilerModule cm, int optNum) =>
        throw Seam.NotPorted("Conditions__new_TEST_PHRASE_OPTION");

    public static ParseNode? AttachTense(CompilerModule cm, ParseNode? cond, int t) =>
        throw Seam.NotPorted("Conditions__attach_tense");

    public static ParseNode? AttachHistoricRequirement(CompilerModule cm, ParseNode? cond, TimePeriod? tp) =>
        throw Seam.NotPorted("Conditions__attach_historic_requirement");

    public static void WriteOutInEnglish(CompilerModule cm, TextStream? OUT, ParseNode? spec) =>
        throw Seam.NotPorted("Conditions__write_out_in_English");

    public static int CompareSpecificityOfCONDITIONs(CompilerModule cm, ParseNode? spec1, ParseNode? spec2) =>
        throw Seam.NotPorted("Conditions__compare_specificity_of_CONDITIONs");

    public static int Count(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Conditions__count");
}
