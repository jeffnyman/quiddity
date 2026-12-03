// Ported from Inform 7, knowledge module: Chapter 3/The Provision Relation.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public BinaryPredicate? RProvision; // R_provision
    public BpFamily? ProvisionBpFamily; // provision_bp_family
}

public static partial class ProvisionRelation
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("ProvisionRelation__start");

    public static void Stock(CompilerModule cm, BpFamily? self, int n) =>
        throw Seam.NotPorted("ProvisionRelation__stock");

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, ref PcalcTerm terms, ref Kind? kindsOfTerms, ref Kind? kindsRequired, TcProblemKit? tck) =>
        throw Seam.NotPorted("ProvisionRelation__typecheck");

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0, ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1) =>
        throw Seam.NotPorted("ProvisionRelation__assert");

    public static int Schema(CompilerModule cm, BpFamily? self, int task, BinaryPredicate? bp, AnnotatedI6Schema? asch) =>
        throw Seam.NotPorted("ProvisionRelation__schema");

    public static void DescribeForIndex(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp) =>
        throw Seam.NotPorted("ProvisionRelation__describe_for_index");
}
