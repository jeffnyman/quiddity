// Ported from Inform 7, assertions module: Chapter 3/Intervention Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>source_text_intervention</c>.</summary>
public sealed class SourceTextIntervention : Allocated
{
    public int Stage;
    public TextStream? Segment;
    public TextStream? Part;
    public TextStream? Seg;
    public InferenceSubject? InfsToIncludeWith;
    public TextStream? Matter;
    public ParseNode? WhereMade;
    public TextStream? Replacing;
}

public sealed partial class AssertionsModule
{
    public const int SegmentLevelInc = 1; // SEGMENT_LEVEL_INC
    public const int SectionLevelInc = 2; // SECTION_LEVEL_INC
    public const int WhenDefiningInc = 3; // WHEN_DEFINING_INC
    public const int AsPreformInc = 4; // AS_PREFORM_INC
    public const int ReplacingInc = 5; // REPLACING_INC
    public const int BeforeLinkStage = 1; // BEFORE_LINK_STAGE
    public const int InsteadLinkStage = 2; // INSTEAD_LINK_STAGE
    public const int AfterLinkStage = 3; // AFTER_LINK_STAGE
    public const int EarlyLinkStage = 4; // EARLY_LINK_STAGE

    public int InclusionSide; // inclusion_side
    public int SectionInclusionWn; // section_inclusion_wn
    public int SegmentInclusionWn; // segment_inclusion_wn
}

public sealed partial class AssertionsNonterminals
{
    private int Inform6InclusionLocationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("inform6_inclusion_location_NTMC");

    private int InclusionSideC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("inclusion_side_NTMC");
}

public static partial class InterventionRequests
{
    public static void Make(CompilerModule cm, ParseNode? PN) =>
        throw Seam.NotPorted("InterventionRequests__make");

    public static SourceTextIntervention? NewSti(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("InterventionRequests__new_sti");

    public static void RememberForSubject(CompilerModule cm, ParseNode? p, InferenceSubject? infs) =>
        throw Seam.NotPorted("InterventionRequests__remember_for_subject");

    public static void Remember(CompilerModule cm, int stage, TextStream? segment, TextStream? part, ParseNode? p, TextStream? seg, TextStream? rep) =>
        throw Seam.NotPorted("InterventionRequests__remember");
}
