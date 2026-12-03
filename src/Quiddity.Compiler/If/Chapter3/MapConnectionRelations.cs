// Ported from Inform 7, if module: Chapter 3/Map Connection Relations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public const int MaxMappingRelationNameLength = 3594; // MAX_MAPPING_RELATION_NAME_LENGTH

    public BpFamily? MapConnectingBpFamily; // map_connecting_bp_family
    public int MmpCallCounter; // mmp_call_counter
}

public sealed partial class IFNonterminals
{
    private int MappingRelationConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("mapping_relation_construction_NTMC");

    private int MappingPrepositionConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("mapping_preposition_construction_NTMC");

    private int NotableDirectionsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_directions_NTMC");
}

public static partial class MapRelations
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("MapRelations__start");

    public static BinaryPredicate? CreateSketchyMappingDirection(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("MapRelations__create_sketchy_mapping_direction");

    public static void MakeMappedPredicate(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("MapRelations__make_mapped_predicate");

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, ref PcalcTerm terms, ref Kind? kindsOfTerms, ref Kind? kindsRequired, TcProblemKit? tck) =>
        throw Seam.NotPorted("MapRelations__typecheck");

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0, ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1) =>
        throw Seam.NotPorted("MapRelations__assert");

    public static void DescribeForIndex(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp) =>
        throw Seam.NotPorted("MapRelations__describe_for_index");

    public static BinaryPredicate? GetMappingRelation(CompilerModule cm, Instance? dir) =>
        throw Seam.NotPorted("MapRelations__get_mapping_relation");

    public static Instance? GetMappingDirection(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("MapRelations__get_mapping_direction");

    public static Instance? GetMappingRelationship(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("MapRelations__get_mapping_relationship");

    public static void CreateRelations(CompilerModule cm) =>
        throw Seam.NotPorted("MapRelations__create_relations");
}
