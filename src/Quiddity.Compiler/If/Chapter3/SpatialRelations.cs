// Ported from Inform 7, if module: Chapter 3/Spatial Relations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public BinaryPredicate? RContainment; // R_containment
    public BinaryPredicate? RSupport; // R_support
    public BinaryPredicate? RIncorporation; // R_incorporation
    public BinaryPredicate? RCarrying; // R_carrying
    public BinaryPredicate? RHolding; // R_holding
    public BinaryPredicate? RWearing; // R_wearing
    public BinaryPredicate? RRoomContainment; // R_room_containment
    public BinaryPredicate? RVisibility; // R_visibility
    public BinaryPredicate? RAudibility; // R_audibility
    public BinaryPredicate? RTouchability; // R_touchability
    public BinaryPredicate? RConcealment; // R_concealment
    public BinaryPredicate? REnclosure; // R_enclosure
}

public static partial class SpatialRelations
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("SpatialRelations__start");

    public static void Stock(CompilerModule cm, BpFamily? self, int n) =>
        throw Seam.NotPorted("SpatialRelations__stock");

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, ref PcalcTerm terms, ref Kind? kindsOfTerms, ref Kind? kindsRequired, TcProblemKit? tck) =>
        throw Seam.NotPorted("SpatialRelations__typecheck");

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0, ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1) =>
        throw Seam.NotPorted("SpatialRelations__assert");

    public static void DescribeForIndex(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp) =>
        throw Seam.NotPorted("SpatialRelations__describe_for_index");
}
