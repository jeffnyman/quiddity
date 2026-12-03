// Ported from Inform 7, imperative module: Chapter 4/Deciding to Defer.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>pcalc_prop_deferral</c>.</summary>
public sealed class PcalcPropDeferral : Allocated
{
    public int Reason;
    public PcalcProp? PropositionToDefer;
    public ParseNode? DeferredFrom;
    public object? DefnRef;
    public Kind?[] CinderKinds = new Kind?[16];
    public InterName? PpdIname;
    public InterName? RtpIname;
}

public sealed partial class ImperativeModule
{
    public const int ConditionDefer = 1; // CONDITION_DEFER
    public const int NowAssertionDefer = 2; // NOW_ASSERTION_DEFER
    public const int ExtremalDefer = 3; // EXTREMAL_DEFER
    public const int LoopDomainDefer = 4; // LOOP_DOMAIN_DEFER
    public const int NumberOfDefer = 5; // NUMBER_OF_DEFER
    public const int TotalDefer = 6; // TOTAL_DEFER
    public const int TotalRealDefer = 7; // TOTAL_REAL_DEFER
    public const int RandomOfDefer = 8; // RANDOM_OF_DEFER
    public const int ListOfDefer = 9; // LIST_OF_DEFER
    public const int MultipurposeDefer = 100; // MULTIPURPOSE_DEFER
    public const int MaxCindersPerDeferral = 16; // MAX_CINDERS_PER_DEFERRAL
    public const int ConditionDusage = -1; // CONDITION_DUSAGE
    public const int LoopDomainDusage = -2; // LOOP_DOMAIN_DUSAGE
    public const int NumberOfDusage = -3; // NUMBER_OF_DUSAGE
    public const int RandomOfDusage = -4; // RANDOM_OF_DUSAGE
    public const int TotalDusage = -5; // TOTAL_DUSAGE
    public const int TotalRealDusage = -6; // TOTAL_REAL_DUSAGE
    public const int ExtremalDusage = -7; // EXTREMAL_DUSAGE
    public const int ListOfDusage = -8; // LIST_OF_DUSAGE

    public PcalcProp? CacheLoopProposition; // cache_loop_proposition
    public PcalcPropDeferral? CacheLoopPdef; // cache_loop_pdef
}

public static partial class Deferrals
{
    public static PcalcPropDeferral? New(CompilerModule cm, PcalcProp? prop, int reason) =>
        throw Seam.NotPorted("Deferrals__new");

    public static PcalcPropDeferral? DeferLoopDomain(CompilerModule cm, PcalcProp? prop) =>
        throw Seam.NotPorted("Deferrals__defer_loop_domain");

    public static int DeferTestOfProposition(CompilerModule cm, ParseNode? substitution, PcalcProp? prop) =>
        throw Seam.NotPorted("Deferrals__defer_test_of_proposition");

    public static int CountCallingsInCondition(CompilerModule cm, PcalcProp? prop) =>
        throw Seam.NotPorted("Deferrals__count_callings_in_condition");

    public static void PrepareToRetrieveCallingsInTestContext(CompilerModule cm, PcalcProp? prop) =>
        throw Seam.NotPorted("Deferrals__prepare_to_retrieve_callings_in_test_context");

    public static void PrepareToRetrieveCallingsInOtherContext(CompilerModule cm, PcalcProp? prop) =>
        throw Seam.NotPorted("Deferrals__prepare_to_retrieve_callings_in_other_context");

    public static void PrepareToRetrieveCallings(CompilerModule cm, PcalcProp? prop, int asTest) =>
        throw Seam.NotPorted("Deferrals__prepare_to_retrieve_callings");

    public static void RetrieveCallingsInTestContext(CompilerModule cm, PcalcProp? prop, int NC) =>
        throw Seam.NotPorted("Deferrals__retrieve_callings_in_test_context");

    public static void RetrieveCallingsInOtherContext(CompilerModule cm, PcalcProp? prop) =>
        throw Seam.NotPorted("Deferrals__retrieve_callings_in_other_context");

    public static void RetrieveCallingsInner(CompilerModule cm, PcalcProp? prop, int NC, int asTest) =>
        throw Seam.NotPorted("Deferrals__retrieve_callings_inner");

    public static InterName? FunctionToTestDescription(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Deferrals__function_to_test_description");

    public static int DeferNowProposition(CompilerModule cm, PcalcProp? prop) =>
        throw Seam.NotPorted("Deferrals__defer_now_proposition");

    public static void CallDeferredFn(CompilerModule cm, PcalcProp? prop, int reason, object? data, Kind? K) =>
        throw Seam.NotPorted("Deferrals__call_deferred_fn");

    public static void CompileMultipleUseProposition(CompilerModule cm, ValueHolster? VH, ParseNode? spec, Kind? K) =>
        throw Seam.NotPorted("Deferrals__compile_multiple_use_proposition");

    public static int DeferNumberOfMatches(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Deferrals__defer_number_of_matches");

    public static int SpecIsVariableOfKindDescription(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Deferrals__spec_is_variable_of_kind_description");

    public static int DeferListOfMatches(CompilerModule cm, ParseNode? spec, Kind? K) =>
        throw Seam.NotPorted("Deferrals__defer_list_of_matches");

    public static int DeferRandomMatch(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Deferrals__defer_random_match");

    public static int HasFiniteDomain(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("Deferrals__has_finite_domain");

    public static int DeferTotalOfMatches(CompilerModule cm, Property? prn, ParseNode? spec) =>
        throw Seam.NotPorted("Deferrals__defer_total_of_matches");

    public static int DeferExtremalMatch(CompilerModule cm, ParseNode? spec, Property? prn, int sign) =>
        throw Seam.NotPorted("Deferrals__defer_extremal_match");

    public static int DeferIfMatches(CompilerModule cm, ParseNode? @in, ParseNode? spec) =>
        throw Seam.NotPorted("Deferrals__defer_if_matches");
}
