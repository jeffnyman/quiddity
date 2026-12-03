// Ported from Inform 7, knowledge module: Chapter 3/Comparative Relations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>comparative_bp_data</c>.</summary>
public sealed class ComparativeBpData : Allocated
{
    public Property? ComparativeProperty;
    public int ComparisonSign;
}

public sealed partial class KnowledgeModule
{
    public BpFamily? PropertyComparisonBpFamily; // property_comparison_bp_family
}

public static partial class ComparativeRelations
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("ComparativeRelations__start");

    public static void Stock(CompilerModule cm, BpFamily? self, int n) =>
        throw Seam.NotPorted("ComparativeRelations__stock");

    public static void Initialise(CompilerModule cm, BinaryPredicate? bp, int sign, Property? prn) =>
        throw Seam.NotPorted("ComparativeRelations__initialise");

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, ref PcalcTerm terms, ref Kind? kindsOfTerms, ref Kind? kindsRequired, TcProblemKit? tck) =>
        throw Seam.NotPorted("ComparativeRelations__typecheck");

    public static int Schema(CompilerModule cm, BpFamily? self, int task, BinaryPredicate? bp, AnnotatedI6Schema? asch) =>
        throw Seam.NotPorted("ComparativeRelations__schema");
}
