// Ported from Inform 7, knowledge module: Chapter 3/Same Property Relation.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public BpFamily? SamePropertyBpFamily; // same_property_bp_family
}

public sealed partial class KnowledgeNonterminals
{
    private int SamePropertyAsConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("same_property_as_construction_NTMC");
}

public static partial class SameAsRelations
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("SameAsRelations__start");

    public static void Stock(CompilerModule cm, BpFamily? self, int n) =>
        throw Seam.NotPorted("SameAsRelations__stock");

    public static Property? BpGetSameAsProperty(CompilerModule cm, BinaryPredicate? bp) =>
        throw Seam.NotPorted("SameAsRelations__bp_get_same_as_property");

    public static void RegisterSamePropertyAs(CompilerModule cm, BinaryPredicate? root, Wording W) =>
        throw Seam.NotPorted("SameAsRelations__register_same_property_as");

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, ref PcalcTerm terms, ref Kind? kindsOfTerms, ref Kind? kindsRequired, TcProblemKit? tck) =>
        throw Seam.NotPorted("SameAsRelations__typecheck");
}
