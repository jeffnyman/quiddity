// Ported from Inform 7, assertions module: Chapter 4/Relation Knowledge.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public static partial class AssertionsRelational
{
    public static void AssertSubtreeInRelationship(CompilerModule cm, ParseNode? value, ParseNode? relationshipSubtree) =>
        throw Seam.NotPorted("Assertions__Relational__assert_subtree_in_relationship");

    public static void SubstituteAtNode(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Assertions__Relational__substitute_at_node");

    public static void AssertRelationBetweenSubtrees(CompilerModule cm, ParseNode? px, BinaryPredicate? bp, ParseNode? py) =>
        throw Seam.NotPorted("Assertions__Relational__assert_relation_between_subtrees");
}
